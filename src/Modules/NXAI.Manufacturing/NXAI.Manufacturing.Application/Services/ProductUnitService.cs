using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Manufacturing.Application.Coordination;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.Queries;
using NXAI.Manufacturing.Domain.Repositories;
using NXAI.Manufacturing.Domain.Rules;
using NXAI.Manufacturing.Domain.Services;
using NXAI.SupplyChain.Application.Contracts.Dtos.ManufacturingInventory;
using NXAI.SupplyChain.Application.Contracts.Exceptions;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.Manufacturing.Application.Services;

/// <summary>
/// 生产 Unit 应用服务：Coordinator 加载上下文 → 聚合根行为 → 仓储/Port 持久化。
/// </summary>
public sealed class ProductUnitService(
    IProductUnitRepository productUnitRepository,
    IWorkOrderRepository workOrderRepository,
    IProductUnitQuery productUnitQuery,
    ManufacturingReferenceCoordinator referenceCoordinator,
    IManufacturingInventoryPort inventoryPort,
    IProductUnitSnAllocator snAllocator,
    IManufacturingInventoryService manufacturingInventory,
    IDeviceLifecycleService deviceLifecycleService) : AbstractAppService, IProductUnitService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(ProductUnitCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var workOrder = await workOrderRepository.GetForWriteAsync(input.WorkOrderId)
                ?? throw new ProductUnitDomainException("工单不存在");

            var unit = ProductUnit.Create(workOrder, input.Remark);
            await productUnitRepository.InsertAsync(unit);
            return new IdDto(unit.Id);
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> BindComponentAsync(long productUnitId, ProductUnitBindComponentDto input)
    {
        input.TrimStringFields();
        try
        {
            var unit = await productUnitRepository.GetForWriteAsync(productUnitId)
                ?? throw new ProductUnitDomainException("生产 Unit 不存在");
            var requiredLines = await referenceCoordinator.GetSerialBomBindLinesAsync(unit.BomId);
            await BindComponentsCoreAsync(
                unit,
                [(input.BomLineId, input.MaterialId, input.ComponentSn)],
                requiredLines,
                input.HardwareProfileJson);
            return ServiceResult();
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> BindComponentsAsync(long productUnitId, ProductUnitBindComponentsDto input)
    {
        input.TrimStringFields();
        if (input.Components is null || input.Components.Count == 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请录入 BOM 要求的全部序列号物料 SN");
        }

        foreach (var item in input.Components)
        {
            item.TrimStringFields();
            if (item.BomLineId <= 0)
            {
                return Problem(HttpStatusCode.BadRequest, "BOM 行无效");
            }

            if (item.MaterialId <= 0)
            {
                return Problem(HttpStatusCode.BadRequest, "物料无效");
            }

            if (item.ComponentSn.IsNullOrWhiteSpace())
            {
                return Problem(HttpStatusCode.BadRequest, "物料 SN 不能为空");
            }
        }

        try
        {
            var unit = await productUnitRepository.GetForWriteAsync(productUnitId)
                ?? throw new ProductUnitDomainException("生产 Unit 不存在");
            var requiredLines = await referenceCoordinator.GetSerialBomBindLinesAsync(unit.BomId);
            var items = input.Components
                .Select(x => (x.BomLineId, x.MaterialId, x.ComponentSn))
                .ToList();
            await BindComponentsCoreAsync(unit, items, requiredLines, input.HardwareProfileJson);
            return ServiceResult();
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> RecordTestAsync(long productUnitId, ProductUnitTestDto input)
    {
        input.TrimStringFields();
        try
        {
            var unit = await productUnitRepository.GetForWriteAsync(productUnitId)
                ?? throw new ProductUnitDomainException("生产 Unit 不存在");

            var testRound = await productUnitRepository.CountTestsAsync(productUnitId) + 1;
            var test = unit.RecordTest(input.Passed, input.FailReason, testRound);
            await productUnitRepository.InsertTestAsync(test);
            await productUnitRepository.UpdateAsync(unit);
            return ServiceResult();
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult<ProductUnitDto>> SealAsync(long productUnitId)
    {
        try
        {
            var unit = await productUnitRepository.GetForWriteAsync(productUnitId)
                ?? throw new ProductUnitDomainException("生产 Unit 不存在");

            var requiredLines = await referenceCoordinator.GetSerialBomBindLinesAsync(unit.BomId);
            var boundLineIds = await productUnitRepository.GetActiveBoundBomLineIdsAsync(productUnitId);
            unit.EnsureCanSeal(requiredLines, boundLineIds);

            var productSn = await snAllocator.AllocateAsync();
            unit.Seal(productSn);
            await productUnitRepository.UpdateAsync(unit);
            return ServiceResult(Map(unit));
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateProductionInboundAsync(ProductUnitInboundDto input)
    {
        try
        {
            var units = (await productUnitRepository.GetByIdsForWriteAsync(input.ProductUnitIds)).ToList();
            if (units.Count != input.ProductUnitIds.Count)
            {
                throw new ProductUnitDomainException("部分 Unit 不存在");
            }

            ProductUnitLifecycleRules.ValidateProductionInboundBatch(units);
            var workOrder = await workOrderRepository.GetForWriteAsync(units[0].WorkOrderId)
                ?? throw new ProductUnitDomainException("工单不存在");

            var product = await referenceCoordinator.GetProductRequiredAsync(workOrder.FinishedProductId);
            WorkOrderReferenceRules.ValidateProductionInboundProduct(product);
            var uomId = product.BaseUomId;
            var productSerialNos = units.Select(x => x.ProductSn!).ToList();

            long inboundId;
            try
            {
                inboundId = await manufacturingInventory.CreateProductionInboundDraftAsync(new ProductionInboundCreationDto
                {
                    WorkOrderId = workOrder.Id,
                    WarehouseId = workOrder.ReceiptWarehouseId,
                    ProductId = workOrder.FinishedProductId,
                    Qty = units.Count,
                    UomId = uomId,
                    ProductSerialNos = productSerialNos,
                });

                await manufacturingInventory.PostProductionInboundWithSerialsAsync(inboundId, productSerialNos);
            }
            catch (SupplyChainInventoryException ex)
            {
                return Problem(HttpStatusCode.BadRequest, ex.Message);
            }

            foreach (var unit in units)
            {
                unit.MarkInbound(inboundId);
            }

            await productUnitRepository.UpdateRangeAsync(units);
            workOrder.RecordProductionInbound(units.Count);
            await workOrderRepository.UpdateAsync(workOrder);
            await RegisterDevicesAfterProductionInboundAsync(units, inboundId);

            return new IdDto(inboundId);
        }
        catch (ProductUnitDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ProductUnitDto?> GetAsync(long productUnitId)
    {
        var unit = await productUnitRepository.GetAsync(productUnitId);
        return unit is null ? null : Map(unit);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<ProductUnitDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await productUnitQuery.SearchAsync(new ProductUnitSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<ProductUnitDto>(input);
        }

        return new PageModelDto<ProductUnitDto>(input, result.Items.Select(Map).ToList(), result.Total);
    }

    /// <summary>绑定关键件：校验 SN、标记已装配并替换生效组件。</summary>
    private async Task BindComponentsCoreAsync(
        ProductUnit unit,
        IReadOnlyList<(long BomLineId, long MaterialId, string ComponentSn)> components,
        IReadOnlyList<SerialBomBindLine> requiredLines,
        string? hardwareProfileJson)
    {
        ProductUnitLifecycleRules.ValidateBindSubmission(components, requiredLines);
        unit.EnsureCanBindComponents(requiredLines);

        var resolvedSerials = new List<(long BomLineId, long MaterialId, string ComponentSn, AssemblySerialRef Serial)>();
        foreach (var item in components)
        {
            await inventoryPort.ValidateMaterialSerialForAssembleAsync(
                unit.WorkOrderId,
                item.MaterialId,
                item.ComponentSn,
                unit.Id);

            var serial = await inventoryPort.GetMaterialSerialAsync(item.MaterialId, item.ComponentSn);
            if (serial.WorkOrderId != unit.WorkOrderId)
            {
                throw new ProductUnitDomainException($"物料序列号[{item.ComponentSn.Trim()}]不属于该工单");
            }

            resolvedSerials.Add((item.BomLineId, item.MaterialId, item.ComponentSn.Trim(), serial));
        }

        foreach (var item in resolvedSerials)
        {
            await inventoryPort.MarkSerialAssembledAsync(
                unit.WorkOrderId,
                item.MaterialId,
                item.ComponentSn,
                unit.Id);
        }

        var bomLineIds = components.Select(x => x.BomLineId).ToHashSet();
        var activeComponents = await productUnitRepository.GetActiveComponentsByBomLineIdsAsync(unit.Id, bomLineIds);
        foreach (var component in activeComponents)
        {
            component.IsActive = false;
        }

        var newComponents = resolvedSerials.Select(item => new ProductUnitComponent
        {
            Id = IdGenerater.GetNextId(),
            ProductUnitId = unit.Id,
            BomLineId = item.BomLineId,
            ComponentType = 0,
            MaterialId = item.MaterialId,
            ComponentSn = item.ComponentSn,
            InventorySerialId = item.Serial.Id,
            IsActive = true,
        }).ToList();

        unit.ApplyHardwareProfile(hardwareProfileJson);
        await productUnitRepository.ReplaceActiveComponentsAsync(activeComponents, newComponents);
        if (!string.IsNullOrWhiteSpace(hardwareProfileJson))
        {
            await productUnitRepository.UpdateAsync(unit);
        }
    }

    /// <summary>完工入库后批量注册设备档案。</summary>
    private async Task RegisterDevicesAfterProductionInboundAsync(
        IReadOnlyList<ProductUnit> units,
        long stockInboundId)
    {
        if (units.Count == 0)
        {
            return;
        }

        var unitIds = units.Select(x => x.Id).ToList();
        var components = await productUnitRepository.GetActiveComponentsByUnitIdsAsync(unitIds);

        var componentsByUnit = components
            .GroupBy(x => x.ProductUnitId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<ProductUnitComponent>)g.ToList());

        var materialIds = components.Select(x => x.MaterialId).Distinct().ToList();
        var materialLabels = await referenceCoordinator.GetMaterialLabelsAsync(materialIds);

        var registrations = new List<ProductionDeviceRegistrationDto>();
        foreach (var unit in units)
        {
            if (!componentsByUnit.TryGetValue(unit.Id, out var unitComponents))
            {
                throw new ProductUnitDomainException("Unit 未绑定关键件 SN，无法注册设备档案");
            }

            var (androidSn, pulseSn) = ProductUnitBoardSerialResolver.Resolve(unitComponents, materialLabels);
            registrations.Add(new ProductionDeviceRegistrationDto
            {
                ProductSn = unit.ProductSn!,
                AndroidMainboardSn = androidSn,
                PulseMainboardSn = pulseSn,
                ProductId = unit.ProductId,
                ProductUnitId = unit.Id,
                StockInboundId = stockInboundId,
                HardwareProfileJson = unit.HardwareProfileJson ?? "{}",
            });
        }

        await deviceLifecycleService.RegisterFromProductionInboundBatchAsync(registrations);
    }

    /// <summary>Unit 聚合 → 详情 DTO。</summary>
    private static ProductUnitDto Map(ProductUnit unit) => new()
    {
        Id = unit.Id,
        WorkOrderId = unit.WorkOrderId,
        ProductId = unit.ProductId,
        BomId = unit.BomId,
        ProductSn = unit.ProductSn,
        LifecycleStatus = unit.LifecycleStatus,
        HardwareProfileJson = unit.HardwareProfileJson,
        TestPassedTime = unit.TestPassedTime,
        SealedTime = unit.SealedTime,
        StockInboundId = unit.StockInboundId,
        Remark = unit.Remark,
    };
}
