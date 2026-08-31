using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NXAI.Infra.Repository.EfCore;
using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Infrastructure.Persistence.EntityConfig;

public sealed class StockInboundConfig : AbstractEntityTypeConfiguration<StockInbound>
{
    public override void Configure(EntityTypeBuilder<StockInbound> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.InboundNo)
            .IsRequired()
            .HasMaxLength(StockInbound.InboundNo_MaxLength);

        builder.Property(x => x.Remark)
            .HasMaxLength(StockInbound.Remark_MaxLength);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.StockInboundId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
