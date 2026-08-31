using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NXAI.Shared.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.ResultModels;
using NXAI.SupplyChain.API.Controllers;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Enums;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using System.Net;
using ProblemDetails = NXAI.Shared.Application.Contracts.ResultModels.ProblemDetails;

namespace NXAI.SupplyChain.Tests.Controllers;

public sealed class PurchaseOrdersControllerTests
{
    [Fact]
    public async Task CreateAsync_WhenServiceSucceeds_Returns201WithId()
    {
        var input = new PurchaseOrderCreationDto
        {
            IdempotencyKey = "po-create-1",
            SupplierId = 1,
            Lines =
            [
                new PurchaseOrderLineCreationDto { LineType = (int)PurchaseOrderLineType.Material, MaterialId = 10, Qty = 5, UomId = 1, UnitPrice = 12.5m },
            ],
        };

        var service = new Mock<IPurchaseOrderService>();
        service
            .Setup(x => x.CreateAsync(input))
            .ReturnsAsync(new IdDto(1001));

        var controller = new PurchaseOrdersController(service.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        controller.HttpContext.Request.Path = "/api/console/supply-chain/purchaseorders";

        var result = await controller.CreateAsync(input);

        var created = Assert.IsType<CreatedResult>(result.Result);
        var idDto = Assert.IsType<IdDto>(created.Value);
        Assert.Equal(1001, idDto.Id);
        service.Verify(x => x.CreateAsync(input), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceFails_ReturnsProblemDetails()
    {
        var input = new PurchaseOrderCreationDto { IdempotencyKey = "po-create-2", SupplierId = 1 };
        var problem = new ProblemDetails(HttpStatusCode.BadRequest, "采购明细不能为空");

        var service = new Mock<IPurchaseOrderService>();
        service
            .Setup(x => x.CreateAsync(input))
            .ReturnsAsync(new ServiceResult<IdDto>(problem));

        var controller = new PurchaseOrdersController(service.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        controller.HttpContext.Request.Path = "/api/console/supply-chain/purchaseorders";

        var result = await controller.CreateAsync(input);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }
}
