using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NXAI.Infra.Repository.EfCore;
using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Infrastructure.Persistence.EntityConfig;

public sealed class PurchaseOrderConfig : AbstractEntityTypeConfiguration<PurchaseOrder>
{
    public override void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.OrderNo)
            .IsRequired()
            .HasMaxLength(PurchaseOrder.OrderNo_MaxLength);

        builder.Property(x => x.IdempotencyKey)
            .IsRequired()
            .HasMaxLength(PurchaseOrder.IdempotencyKey_MaxLength);

        builder.Property(x => x.Remark)
            .HasMaxLength(PurchaseOrder.Remark_MaxLength);

        builder.Property(x => x.TotalAmount)
            .HasColumnType("decimal(18,4)");

        builder.HasIndex(x => x.OrderNo).IsUnique();
        builder.HasIndex(x => x.IdempotencyKey).IsUnique();

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
