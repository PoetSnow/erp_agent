using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>
/// 客户扩展：私有化、API、计费
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/Customers/{{customerId:long}}")]
public sealed class CustomerExtensionsController(ICustomerExtensionService service) : ConsoleApiController
{
    [HttpGet("private-deploy")]
    [ProducesResponseType(typeof(CustomerPrivateDeployDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerPrivateDeployDto>> GetPrivateDeployAsync(
        [FromRoute] long customerId,
        CancellationToken cancellationToken)
    {
        var dto = await service.GetPrivateDeployAsync(customerId, cancellationToken);
        return dto is null ? NotFound() : dto;
    }

    [HttpPut("private-deploy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SavePrivateDeployAsync(
        [FromRoute] long customerId,
        [FromBody] CustomerPrivateDeploySaveDto input,
        CancellationToken cancellationToken)
        => Result(await service.SavePrivateDeployAsync(customerId, input, cancellationToken));

    [HttpGet("api-keys")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerApiKeyDto>>> ListApiKeysAsync(
        [FromRoute] long customerId,
        CancellationToken cancellationToken)
        => Ok(await service.ListApiKeysAsync(customerId, cancellationToken));

    [HttpPost("api-keys")]
    [ProducesResponseType(typeof(CustomerApiKeyCreatedDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CustomerApiKeyCreatedDto>> CreateApiKeyAsync(
        [FromRoute] long customerId,
        [FromBody] CustomerApiKeyCreationDto input,
        CancellationToken cancellationToken)
        => CreatedResult(await service.CreateApiKeyAsync(customerId, input, cancellationToken));

    [HttpPost("api-keys/{keyId:long}/disable")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DisableApiKeyAsync(
        [FromRoute] long customerId,
        [FromRoute] long keyId,
        CancellationToken cancellationToken)
        => Result(await service.DisableApiKeyAsync(customerId, keyId, cancellationToken));

    [HttpGet("api-call-logs")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<CustomerApiCallLogDto>>> GetApiCallLogsAsync(
        [FromRoute] long customerId,
        [FromQuery] SearchPagedDto paging,
        CancellationToken cancellationToken)
    {
        var input = new CustomerApiCallLogSearchDto
        {
            CustomerId = customerId,
            PageIndex = paging.PageIndex,
            PageSize = paging.PageSize,
            Keywords = paging.Keywords,
        };
        return await service.GetApiCallLogsPagedAsync(input, cancellationToken);
    }

    [HttpGet("billing-account")]
    [ProducesResponseType(typeof(CustomerBillingAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerBillingAccountDto>> GetBillingAccountAsync(
        [FromRoute] long customerId,
        CancellationToken cancellationToken)
    {
        var dto = await service.GetBillingAccountAsync(customerId, cancellationToken);
        return dto is null ? NotFound() : dto;
    }

    [HttpPut("billing-account")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SaveBillingAccountAsync(
        [FromRoute] long customerId,
        [FromBody] CustomerBillingAccountSaveDto input,
        CancellationToken cancellationToken)
        => Result(await service.SaveBillingAccountAsync(customerId, input, cancellationToken));

    [HttpPost("billing-account/top-up")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> TopUpBalanceAsync(
        [FromRoute] long customerId,
        [FromBody] CustomerBalanceTopUpDto input,
        CancellationToken cancellationToken)
        => Result(await service.TopUpBalanceAsync(customerId, input, cancellationToken));

    [HttpGet("balance-transactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<CustomerBalanceTransactionDto>>> GetBalanceTransactionsAsync(
        [FromRoute] long customerId,
        [FromQuery] SearchPagedDto paging,
        CancellationToken cancellationToken)
    {
        var input = new CustomerBalanceTransactionSearchDto
        {
            CustomerId = customerId,
            PageIndex = paging.PageIndex,
            PageSize = paging.PageSize,
        };
        return await service.GetBalanceTransactionsPagedAsync(input, cancellationToken);
    }
}

/// <summary>
/// 计费模式字典
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/CustomerBillingModes")]
public sealed class CustomerBillingModesController(ICustomerExtensionService service) : ConsoleApiController
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerBillingModeDto>>> ListAsync(CancellationToken cancellationToken)
        => Ok(await service.ListBillingModesAsync(cancellationToken));
}
