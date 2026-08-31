using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

using NXAI.Infra.Repository.Interceptor;

using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationEntitlementOrderService(
    ICustomerRepository customerRepo,
    IRegulationEntitlementOrderRepository orderRepo,
    IRegulationEntitlementGrantRepository grantRepo,
    IRegulationEntitlementOrderQuery orderQuery,
    IEfBasicRepository<CustomerProfile> customerBasicRepo,
    IEfBasicRepository<RegulationEntitlementSku> skuBasicRepo) : AbstractAppService, IRegulationEntitlementOrderService
{
    [UnitOfWork]
    public async Task<ServiceResult<IdDto>> CreateManualOrderAsync(RegulationEntitlementOrderManualCreationDto input)
    {
        input.TrimStringFields();
        if (input.Lines.Count == 0)
        {
            return Problem(HttpStatusCode.BadRequest, "At least one order line is required");
        }

        var customer = await customerRepo.GetAsync(input.CustomerId);
        if (customer is null)
        {
            return Problem(HttpStatusCode.NotFound, "Customer does not exist");
        }

        var skuIds = input.Lines.Select(x => x.SkuId).Distinct().ToList();
        var skus = await skuBasicRepo
            .Where(x => skuIds.Contains(x.Id) && x.Status && !x.IsDeleted)
            .ToListAsync();

        if (skus.Count != skuIds.Count)
        {
            return Problem(HttpStatusCode.BadRequest, "Some SKUs are invalid or disabled");
        }

        if (skus.Any(x => x.SkuScope != (int)RegulationEntitlementSkuScope.Customer))
        {
            return Problem(HttpStatusCode.BadRequest, "平台专属收费包不能用于客户开单");
        }

        foreach (var line in input.Lines)
        {
            if (line.Quantity <= 0)
            {
                return Problem(HttpStatusCode.BadRequest, "Quantity must be greater than 0");
            }
        }

        var skuMap = skus.ToDictionary(x => x.Id);
        var orderId = IdGenerater.GetNextId();
        var orderNo = await AllocateOrderNoAsync();
        var now = DateTime.UtcNow;
        decimal totalAmount = 0;
        var orderLines = new List<RegulationEntitlementOrderLine>();

        foreach (var lineInput in input.Lines)
        {
            var sku = skuMap[lineInput.SkuId];
            var amount = sku.Price * lineInput.Quantity;
            totalAmount += amount;
            orderLines.Add(new RegulationEntitlementOrderLine
            {
                Id = IdGenerater.GetNextId(),
                OrderId = orderId,
                SkuId = sku.Id,
                SkuCode = sku.Code,
                SkuName = sku.Name,
                Quantity = lineInput.Quantity,
                UnitPrice = sku.Price,
                Amount = amount,
                DurationDays = sku.DurationDays,
                EntitlementSpecJson = sku.EntitlementSpecJson,
                StackPolicy = sku.StackPolicy,
                CreateTime = now,
            });
        }

        var order = new RegulationEntitlementOrder
        {
            Id = orderId,
            OrderNo = orderNo,
            CustomerId = input.CustomerId,
            Source = (int)RegulationEntitlementOrderSource.Console,
            Status = (int)RegulationEntitlementOrderStatus.Paid,
            TotalAmount = totalAmount,
            Currency = "CNY",
            Remark = input.Remark ?? string.Empty,
            PaidTime = now,
        };

        await orderRepo.InsertAsync(order);
        foreach (var line in orderLines)
        {
            await orderRepo.InsertLineAsync(line);
            await FulfillGrantAsync(order, line, now);
        }

        return new IdDto(orderId);
    }

    public async Task<RegulationEntitlementOrderDto?> GetAsync(long id)
    {
        var order = await orderRepo.GetAsync(id);
        if (order is null)
        {
            return null;
        }

        var lines = await orderRepo.ListLinesByOrderIdAsync(id);
        var grants = await grantRepo.ListByOrderIdAsync(id);

        var customer = await customerBasicRepo.GetAsync(order.CustomerId);
        var skuIds = grants.Select(x => x.SkuId).Distinct().ToList();
        var skus = skuIds.Count > 0
            ? await skuBasicRepo.Where(x => skuIds.Contains(x.Id)).ToListAsync()
            : [];
        var skuMap = skus.ToDictionary(x => x.Id, x => x.Name);
        return MapOrder(order, customer?.Name, lines, grants, skuMap);
    }

    public async Task<PageModelDto<RegulationEntitlementOrderDto>> GetPagedAsync(RegulationEntitlementOrderSearchDto input)
    {
        input.TrimStringFields();
        var result = await orderQuery.SearchAsync(new RegulationEntitlementOrderSearchCriteria
        {
            Keywords = input.Keywords,
            CustomerId = input.CustomerId,
            Status = input.Status.HasValue ? (int)input.Status.Value : null,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationEntitlementOrderDto>(input);
        }

        var customerIds = result.Items.Select(x => x.CustomerId).Distinct().ToList();
        var customers = await customerBasicRepo
            .Where(x => customerIds.Contains(x.Id))
            .ToListAsync();
        var customerMap = customers.ToDictionary(x => x.Id, x => x.Name);

        var dtos = result.Items
            .Select(x => MapOrder(x, customerMap.GetValueOrDefault(x.CustomerId), [], []))
            .ToList();

        return new PageModelDto<RegulationEntitlementOrderDto>(input, dtos, result.Total);
    }

    private async Task FulfillGrantAsync(RegulationEntitlementOrder order, RegulationEntitlementOrderLine line, DateTime now)
    {
        var stackPolicy = (RegulationEntitlementStackPolicy)line.StackPolicy;
        var durationDays = line.DurationDays * line.Quantity;

        if (stackPolicy == RegulationEntitlementStackPolicy.Replace)
        {
            await grantRepo.RevokeAllActiveByCustomerAsync(order.CustomerId);
        }

        if (stackPolicy == RegulationEntitlementStackPolicy.Extend)
        {
            var existing = await grantRepo.FindLatestActiveByCustomerAndSkuAsync(order.CustomerId, line.SkuId);
            if (existing is not null)
            {
                var baseTime = existing.ExpireAt.HasValue && existing.ExpireAt > now ? existing.ExpireAt.Value : now;
                existing.ExpireAt = baseTime.AddDays(durationDays);
                existing.SpecJson = line.EntitlementSpecJson;
                existing.OrderId = order.Id;
                existing.OrderLineId = line.Id;
                existing.Remark = order.Remark;
                await grantRepo.UpdateAsync(existing);
                return;
            }
        }

        await grantRepo.InsertAsync(new RegulationEntitlementGrant
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = order.CustomerId,
            SkuId = line.SkuId,
            OrderId = order.Id,
            OrderLineId = line.Id,
            SpecJson = line.EntitlementSpecJson,
            EffectiveFrom = now,
            ExpireAt = durationDays > 0 ? now.AddDays(durationDays) : null,
            Status = (int)RegulationEntitlementGrantStatus.Active,
            Source = order.Source,
            Remark = order.Remark,
        });
    }

    private async Task<string> AllocateOrderNoAsync()
    {
        var prefix = $"REO{DateTime.UtcNow:yyyyMMdd}";
        var count = await orderRepo.CountByOrderNoPrefixAsync(prefix);
        return $"{prefix}{(count + 1):D4}";
    }

    private static RegulationEntitlementOrderDto MapOrder(
        RegulationEntitlementOrder order,
        string? customerName,
        IReadOnlyList<RegulationEntitlementOrderLine> lines,
        IReadOnlyList<RegulationEntitlementGrant> grants,
        IReadOnlyDictionary<long, string>? skuMap = null) =>
        new()
        {
            Id = order.Id,
            OrderNo = order.OrderNo,
            CustomerId = order.CustomerId,
            CustomerName = customerName,
            Source = (RegulationEntitlementOrderSource)order.Source,
            Status = (RegulationEntitlementOrderStatus)order.Status,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,
            MallOrderId = order.MallOrderId,
            Remark = order.Remark,
            PaidTime = order.PaidTime,
            CreateTime = order.CreateTime,
            Lines = lines.Select(MapLine).ToList(),
            Grants = grants.Select(g => MapGrant(g, customerName, skuMap?.GetValueOrDefault(g.SkuId), order.OrderNo)).ToList(),
        };

    private static RegulationEntitlementOrderLineDto MapLine(RegulationEntitlementOrderLine line) =>
        new()
        {
            Id = line.Id,
            OrderId = line.OrderId,
            SkuId = line.SkuId,
            SkuCode = line.SkuCode,
            SkuName = line.SkuName,
            Quantity = line.Quantity,
            UnitPrice = line.UnitPrice,
            Amount = line.Amount,
            DurationDays = line.DurationDays,
            EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(line.EntitlementSpecJson),
            StackPolicy = (RegulationEntitlementStackPolicy)line.StackPolicy,
        };

    private static RegulationEntitlementGrantDto MapGrant(
        RegulationEntitlementGrant grant,
        string? customerName,
        string? skuName,
        string? orderNo) =>
        new()
        {
            Id = grant.Id,
            CustomerId = grant.CustomerId,
            CustomerName = customerName,
            SkuId = grant.SkuId,
            SkuName = skuName,
            OrderId = grant.OrderId,
            OrderNo = orderNo,
            EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(grant.SpecJson),
            EffectiveFrom = grant.EffectiveFrom,
            ExpireAt = grant.ExpireAt,
            Status = (RegulationEntitlementGrantStatus)grant.Status,
            Source = (RegulationEntitlementOrderSource)grant.Source,
            Remark = grant.Remark,
            CreateTime = grant.CreateTime,
        };
}
