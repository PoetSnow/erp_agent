using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NXAI.Infra.Repository.EfCore;
using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Infrastructure.Persistence.EntityConfig;

public sealed class PurchaseOrderLineConfig : AbstractEntityTypeConfiguration<PurchaseOrderLine>
{
    public override void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Remark)
            .HasMaxLength(PurchaseOrderLine.Remark_MaxLength);

        builder.Property(x => x.IdempotencyKey)
            .HasMaxLength(PurchaseOrderLine.IdempotencyKey_MaxLength);

        builder.Property(x => x.Qty)
            .HasColumnType("decimal(18,4)");

        builder.Property(x => x.ReceivedQty)
            .HasColumnType("decimal(18,4)");

        builder.Property(x => x.UnitPrice)
            .HasColumnType("decimal(18,4)");

        builder.HasIndex(x => new { x.PurchaseOrderId, x.LineNo }).IsUnique();
        builder.HasIndex(x => new { x.PurchaseOrderId, x.IdempotencyKey }).IsUnique();
        builder.HasIndex(x => new { x.PurchaseOrderId, x.LineType, x.MaterialId });
        builder.HasIndex(x => new { x.PurchaseOrderId, x.LineType, x.ProductId });
    }
}
