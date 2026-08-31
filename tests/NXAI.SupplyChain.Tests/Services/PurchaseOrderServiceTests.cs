using Moq;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Enums;
using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Services;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;
using System.Net;

namespace NXAI.SupplyChain.Tests.Services;

public sealed class PurchaseOrderServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenIdempotencyKeyExists_ReturnsSameIdWithoutInsert()
    {
        var existing = new PurchaseOrder(
            99,
            "PO202601010001",
            1,
            PurchaseOrder.CategoryMaterial,
            DateTime.Now,
            null,
            string.Empty,
            "existing-key");

        var purchaseOrderRepo = new Mock<IPurchaseOrderRepository>();
        purchaseOrderRepo
            .Setup(x => x.FindByIdempotencyKeyAsync("existing-key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var coordinator = CreateCoordinator(supplierExists: true, materialExists: true, unitExists: true);
        var allocatorMock = new Mock<IPurchaseOrderNumberAllocator>();
        allocatorMock
            .Setup(x => x.AllocateAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(NXAI.SupplyChain.Domain.ValueObjects.PurchaseOrderNumber.Create(DateTime.Now, 1));

        var service = new PurchaseOrderService(
            purchaseOrderRepo.Object,
            Mock.Of<IPurchaseOrderQuery>(),
            allocatorMock.Object,
            coordinator);

        var input = new PurchaseOrderCreationDto
        {
            IdempotencyKey = "existing-key",
            SupplierId = 1,
            Lines =
            [
                new PurchaseOrderLineCreationDto
                {
                    LineType = (int)PurchaseOrderLineType.Material,
                    MaterialId = 1,
                    Qty = 1,
                    UomId = 1,
                },
            ],
        };

        var result = await service.CreateAsync(input);

        Assert.True(result.IsSuccess);
        Assert.Equal(99, result.Content!.Id);
        purchaseOrderRepo.Verify(
            x => x.InsertAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenCoordinatorValidationFails_ReturnsBadRequest()
    {
        var purchaseOrderRepo = new Mock<IPurchaseOrderRepository>();
        purchaseOrderRepo
            .Setup(x => x.FindByIdempotencyKeyAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PurchaseOrder?)null);

        var coordinator = CreateCoordinator(supplierExists: false);
        var allocator = Mock.Of<IPurchaseOrderNumberAllocator>();
        var service = new PurchaseOrderService(
            purchaseOrderRepo.Object,
            Mock.Of<IPurchaseOrderQuery>(),
            allocator,
            coordinator);

        var input = new PurchaseOrderCreationDto
        {
            IdempotencyKey = "new-key",
            SupplierId = 1,
            Lines =
            [
                new PurchaseOrderLineCreationDto
                {
                    LineType = (int)PurchaseOrderLineType.Material,
                    MaterialId = 1,
                    Qty = 1,
                    UomId = 1,
                },
            ],
        };

        var result = await service.CreateAsync(input);

        Assert.False(result.IsSuccess);
        Assert.Equal((int)HttpStatusCode.BadRequest, result.ProblemDetails!.Status);
        Assert.Contains("供应商不存在", result.ProblemDetails.Detail);
    }

    private static SupplyChainReferenceCoordinator CreateCoordinator(
        bool supplierExists = true,
        bool materialExists = true,
        bool unitExists = true)
    {
        var supplierReader = new Mock<ISupplierReader>();
        supplierReader
            .Setup(x => x.GetAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplierExists ? new SupplierRef { Id = 1 } : null);

        var materialReader = new Mock<IMaterialReader>();
        materialReader
            .Setup(x => x.GetAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(materialExists
                ? new MaterialRef
                {
                    MaterialId = 1,
                    Code = "M1",
                    IsPurchasable = true,
                    Status = true,
                }
                : null);

        var unitReader = new Mock<IUnitReader>();
        unitReader
            .Setup(x => x.GetAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(unitExists ? new UnitRef { Id = 1 } : null);

        return new SupplyChainReferenceCoordinator(
            supplierReader.Object,
            materialReader.Object,
            Mock.Of<IProductReader>(),
            Mock.Of<IWarehouseReader>(),
            unitReader.Object,
            Mock.Of<ISalesFulfillmentReader>());
    }
}
