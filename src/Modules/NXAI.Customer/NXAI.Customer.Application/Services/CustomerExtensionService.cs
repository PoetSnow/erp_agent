using System.Security.Cryptography;
using System.Text;
using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class CustomerExtensionService(
    ICustomerRepository customerRepo,
    IEfBasicRepository<CustomerPrivateDeploy> privateDeployRepo,
    IEfBasicRepository<CustomerApiKey> apiKeyRepo,
    IEfBasicRepository<CustomerApiCallLog> apiCallLogRepo,
    IEfBasicRepository<CustomerBillingMode> billingModeRepo,
    IEfBasicRepository<CustomerBillingAccount> billingAccountRepo,
    IEfBasicRepository<CustomerBalanceTransaction> balanceTxnRepo) : AbstractAppService, ICustomerExtensionService
{
    public async Task<CustomerPrivateDeployDto?> GetPrivateDeployAsync(
        long customerId,
        CancellationToken cancellationToken = default)
    {
        if (!await customerRepo.ExistsAsync(customerId, cancellationToken))
        {
            return null;
        }

        var entity = await privateDeployRepo.GetAsync(customerId, cancellationToken: cancellationToken);
        return entity is null ? null : MapPrivateDeploy(entity);
    }

    public async Task<ServiceResult> SavePrivateDeployAsync(
        long customerId,
        CustomerPrivateDeploySaveDto input,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepo.GetForWriteAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        if (!customer.IsPrivateDeploy)
        {
            return Problem(HttpStatusCode.BadRequest, "请先在客户主档开启「私有化部署」");
        }

        input.TrimStringFields();
        var entity = await privateDeployRepo.GetAsync(customerId, writeDb: true, cancellationToken: cancellationToken);
        if (entity is null)
        {
            entity = new CustomerPrivateDeploy { Id = customerId };
            Mapper.Map(input, entity);
            await privateDeployRepo.InsertAsync(entity, cancellationToken);
        }
        else
        {
            Mapper.Map(input, entity);
            await privateDeployRepo.UpdateAsync(entity, cancellationToken);
        }

        return ServiceResult();
    }

    public async Task<IReadOnlyList<CustomerApiKeyDto>> ListApiKeysAsync(
        long customerId,
        CancellationToken cancellationToken = default)
    {
        if (!await customerRepo.ExistsAsync(customerId, cancellationToken))
        {
            return [];
        }

        var items = await apiKeyRepo
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return Mapper.Map<List<CustomerApiKeyDto>>(items);
    }

    public async Task<ServiceResult<CustomerApiKeyCreatedDto>> CreateApiKeyAsync(
        long customerId,
        CustomerApiKeyCreationDto input,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepo.GetAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        if (!customer.OpenApiEnabled)
        {
            return Problem(HttpStatusCode.BadRequest, "请先在客户主档开启「开放 API」");
        }

        input.TrimStringFields();
        var prefix = $"nx{customerId % 10000:D4}";
        var plainKey = $"{prefix}_{Guid.NewGuid():N}";
        var entity = new CustomerApiKey
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = customerId,
            KeyPrefix = prefix,
            KeyHash = HashKey(plainKey),
            AllowedModalities = input.AllowedModalities,
            DailyLimit = input.DailyLimit,
            Status = (int)CustomerApiKeyStatus.Active,
            ExpireTime = input.ExpireTime,
            Remark = input.Remark,
        };

        await apiKeyRepo.InsertAsync(entity, cancellationToken);
        await EnsureBillingAccountAsync(customerId, cancellationToken);

        var dto = Mapper.Map<CustomerApiKeyCreatedDto>(entity);
        dto.PlainKey = plainKey;
        return dto;
    }

    public async Task<ServiceResult> DisableApiKeyAsync(
        long customerId,
        long keyId,
        CancellationToken cancellationToken = default)
    {
        var entity = await apiKeyRepo.GetAsync(keyId, writeDb: true, cancellationToken: cancellationToken);
        if (entity is null || entity.CustomerId != customerId)
        {
            return Problem(HttpStatusCode.NotFound, "API 密钥不存在");
        }

        entity.Status = (int)CustomerApiKeyStatus.Disabled;
        await apiKeyRepo.UpdateAsync(entity, cancellationToken);
        return ServiceResult();
    }

    public async Task<PageModelDto<CustomerApiCallLogDto>> GetApiCallLogsPagedAsync(
        CustomerApiCallLogSearchDto input,
        CancellationToken cancellationToken = default)
    {
        var where = ExpressionCreator
            .New<CustomerApiCallLog>()
            .And(x => x.CustomerId == input.CustomerId);

        var total = await apiCallLogRepo.CountAsync(where, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PageModelDto<CustomerApiCallLogDto>(input);
        }

        var items = await apiCallLogRepo
            .Where(where)
            .OrderByDescending(x => x.CreateTime)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = Mapper.Map<List<CustomerApiCallLogDto>>(items);
        return new PageModelDto<CustomerApiCallLogDto>(input, dtos, total);
    }

    public async Task<IReadOnlyList<CustomerBillingModeDto>> ListBillingModesAsync(
        CancellationToken cancellationToken = default)
    {
        var items = await billingModeRepo
            .Where(x => x.Status == 1)
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Mapper.Map<List<CustomerBillingModeDto>>(items);
    }

    public async Task<CustomerBillingAccountDto?> GetBillingAccountAsync(
        long customerId,
        CancellationToken cancellationToken = default)
    {
        if (!await customerRepo.ExistsAsync(customerId, cancellationToken))
        {
            return null;
        }

        var account = await billingAccountRepo.GetAsync(customerId, cancellationToken: cancellationToken);
        if (account is null)
        {
            return new CustomerBillingAccountDto
            {
                CustomerId = customerId,
                Currency = "CNY",
                Status = 1,
            };
        }

        return await MapBillingAccountAsync(account, cancellationToken);
    }

    public async Task<ServiceResult> SaveBillingAccountAsync(
        long customerId,
        CustomerBillingAccountSaveDto input,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepo.GetAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        if (input.BillingModeId.HasValue
            && !await billingModeRepo.AnyAsync(x => x.Id == input.BillingModeId, cancellationToken: cancellationToken))
        {
            return Problem(HttpStatusCode.BadRequest, "计费模式不存在");
        }

        var entity = await billingAccountRepo.GetAsync(customerId, writeDb: true, cancellationToken: cancellationToken);
        if (entity is null)
        {
            entity = new CustomerBillingAccount
            {
                Id = customerId,
                BillingModeId = input.BillingModeId,
                CreditLimit = input.CreditLimit,
                Status = input.Status,
            };
            await billingAccountRepo.InsertAsync(entity, cancellationToken);
        }
        else
        {
            entity.BillingModeId = input.BillingModeId;
            entity.CreditLimit = input.CreditLimit;
            entity.Status = input.Status;
            await billingAccountRepo.UpdateAsync(entity, cancellationToken);
        }

        return ServiceResult();
    }

    public async Task<ServiceResult> TopUpBalanceAsync(
        long customerId,
        CustomerBalanceTopUpDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.Amount <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "充值金额必须大于 0");
        }

        var customer = await customerRepo.GetAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        input.TrimStringFields();
        var account = await billingAccountRepo.GetAsync(customerId, writeDb: true, cancellationToken: cancellationToken);
        if (account is null)
        {
            account = new CustomerBillingAccount { Id = customerId };
            await billingAccountRepo.InsertAsync(account, cancellationToken);
        }

        account.Balance += input.Amount;
        await billingAccountRepo.UpdateAsync(account, cancellationToken);

        await balanceTxnRepo.InsertAsync(new CustomerBalanceTransaction
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = customerId,
            TxnType = (int)CustomerBalanceTxnType.TopUp,
            Amount = input.Amount,
            BalanceAfter = account.Balance,
            RefNo = input.RefNo,
            Remark = input.Remark,
        }, cancellationToken);

        return ServiceResult();
    }

    public async Task<PageModelDto<CustomerBalanceTransactionDto>> GetBalanceTransactionsPagedAsync(
        CustomerBalanceTransactionSearchDto input,
        CancellationToken cancellationToken = default)
    {
        var where = ExpressionCreator
            .New<CustomerBalanceTransaction>()
            .And(x => x.CustomerId == input.CustomerId);

        var total = await balanceTxnRepo.CountAsync(where, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PageModelDto<CustomerBalanceTransactionDto>(input);
        }

        var items = await balanceTxnRepo
            .Where(where)
            .OrderByDescending(x => x.CreateTime)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = Mapper.Map<List<CustomerBalanceTransactionDto>>(items);
        return new PageModelDto<CustomerBalanceTransactionDto>(input, dtos, total);
    }

    private async Task EnsureBillingAccountAsync(long customerId, CancellationToken cancellationToken)
    {
        if (await billingAccountRepo.AnyAsync(x => x.Id == customerId, cancellationToken: cancellationToken))
        {
            return;
        }

        await billingAccountRepo.InsertAsync(new CustomerBillingAccount { Id = customerId }, cancellationToken);
    }

    private async Task<CustomerBillingAccountDto> MapBillingAccountAsync(
        CustomerBillingAccount account,
        CancellationToken cancellationToken)
    {
        var dto = Mapper.Map<CustomerBillingAccountDto>(account);
        dto.CustomerId = account.Id;

        if (account.BillingModeId.HasValue)
        {
            var mode = await billingModeRepo.GetAsync(account.BillingModeId.Value, cancellationToken: cancellationToken);
            dto.BillingModeName = mode?.Name;
        }

        return dto;
    }

    private static CustomerPrivateDeployDto MapPrivateDeploy(CustomerPrivateDeploy entity) =>
        new()
        {
            CustomerId = entity.Id,
            ApiBaseUrl = entity.ApiBaseUrl,
            ServerHost = entity.ServerHost,
            ServerPort = entity.ServerPort,
            DbSecretRef = entity.DbSecretRef,
            SyncStatus = (CustomerPrivateDeploySyncStatus)entity.SyncStatus,
            LastSyncTime = entity.LastSyncTime,
            ConfigJson = entity.ConfigJson,
            Remark = entity.Remark,
        };

    private static string HashKey(string plainKey)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainKey));
        return Convert.ToHexString(bytes);
    }
}
