using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository.EfCore;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;
using System.Reflection;

namespace NXAI.SupplyChain.Infrastructure.Persistence;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(PurchaseOrder).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PurchaseOrder>().ToTable("sc_purchase_order");
        modelBuilder.Entity<PurchaseOrderLine>().ToTable("sc_purchase_order_line");
        modelBuilder.Entity<StockInbound>().ToTable("sc_stock_inbound");
        modelBuilder.Entity<StockInboundLine>().ToTable("sc_stock_inbound_line");
        modelBuilder.Entity<StockInboundSerial>().ToTable("sc_stock_inbound_serial");
        modelBuilder.Entity<InventoryBalance>().ToTable("sc_inventory_balance");
        modelBuilder.Entity<InventorySerial>().ToTable("sc_inventory_serial");
        modelBuilder.Entity<StockTransaction>().ToTable("sc_stock_transaction");
        modelBuilder.Entity<PurchaseReturn>().ToTable("sc_purchase_return");
        modelBuilder.Entity<PurchaseReturnLine>().ToTable("sc_purchase_return_line");
        modelBuilder.Entity<PurchaseReturnSerial>().ToTable("sc_purchase_return_serial");
        modelBuilder.Entity<StockOutbound>().ToTable("sc_stock_outbound");
        modelBuilder.Entity<StockOutboundLine>().ToTable("sc_stock_outbound_line");
        modelBuilder.Entity<StockOutboundSerial>().ToTable("sc_stock_outbound_serial");

        modelBuilder.Entity<StockInbound>()
            .HasIndex(e => e.InboundNo)
            .IsUnique();

        modelBuilder.Entity<StockInboundSerial>()
            .HasIndex(e => new { e.MaterialId, e.SerialNo })
            .IsUnique()
            .HasFilter("material_id IS NOT NULL");

        modelBuilder.Entity<StockInboundSerial>()
            .HasIndex(e => new { e.ProductId, e.SerialNo })
            .IsUnique()
            .HasFilter("product_id IS NOT NULL");

        modelBuilder.Entity<InventoryBalance>()
            .HasIndex(e => new { e.WarehouseId, e.MaterialId })
            .IsUnique()
            .HasFilter("material_id IS NOT NULL");

        modelBuilder.Entity<InventoryBalance>()
            .HasIndex(e => new { e.WarehouseId, e.ProductId })
            .IsUnique()
            .HasFilter("product_id IS NOT NULL");

        modelBuilder.Entity<InventorySerial>()
            .HasIndex(e => new { e.MaterialId, e.SerialNo })
            .IsUnique()
            .HasFilter("material_id IS NOT NULL");

        modelBuilder.Entity<InventorySerial>()
            .HasIndex(e => new { e.ProductId, e.SerialNo })
            .IsUnique()
            .HasFilter("product_id IS NOT NULL");

        modelBuilder.Entity<PurchaseReturn>()
            .HasIndex(e => e.ReturnNo)
            .IsUnique();

        modelBuilder.Entity<PurchaseReturnLine>()
            .HasIndex(e => new { e.PurchaseReturnId, e.LineNo })
            .IsUnique();

        modelBuilder.Entity<PurchaseReturnSerial>()
            .HasIndex(e => new { e.MaterialId, e.SerialNo })
            .IsUnique();

        modelBuilder.Entity<StockOutbound>()
            .HasIndex(e => e.OutboundNo)
            .IsUnique();

        modelBuilder.Entity<StockOutboundSerial>()
            .HasIndex(e => new { e.ProductId, e.SerialNo })
            .IsUnique();
    }
}
