using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NXAI.Infra.Repository.EfCore;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;

namespace NXAI.SupplyChain.Infrastructure.Persistence.EntityConfig;

public sealed class StockInboundLineConfig : AbstractEntityTypeConfiguration<StockInboundLine>
{
    public override void Configure(EntityTypeBuilder<StockInboundLine> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Qty).HasColumnType("decimal(18,4)");
        builder.Property(x => x.Remark).HasMaxLength(StockInboundLine.Remark_MaxLength);
    }
}
