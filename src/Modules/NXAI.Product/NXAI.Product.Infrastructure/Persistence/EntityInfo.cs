using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository.EfCore;
using NXAI.Product.Domain.Aggregates;
using ProductEntity = NXAI.Product.Domain.Aggregates.Product;
using System.Reflection;

namespace NXAI.Product.Infrastructure.Persistence;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(ProductEntity).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>().ToTable("pd_product");
        modelBuilder.Entity<Bom>().ToTable("pd_bom");
        modelBuilder.Entity<BomLine>().ToTable("pd_bom_line");
    }
}
