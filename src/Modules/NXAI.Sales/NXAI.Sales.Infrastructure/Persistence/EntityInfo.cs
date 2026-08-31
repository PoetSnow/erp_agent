using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository.EfCore;
using NXAI.Sales.Domain.Aggregates;
using System.Reflection;

namespace NXAI.Sales.Infrastructure.Persistence;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(SalesOrder).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SalesOrder>().ToTable("sal_sales_order");
        modelBuilder.Entity<SalesOrderKit>().ToTable("sal_sales_order_kit");
        modelBuilder.Entity<SalesOrderLine>().ToTable("sal_sales_order_line");

        modelBuilder.Entity<SalesOrder>()
            .HasIndex(e => e.OrderNo)
            .IsUnique();

        modelBuilder.Entity<SalesOrder>()
            .HasIndex(e => e.IdempotencyKey)
            .IsUnique();

        modelBuilder.Entity<SalesOrderKit>()
            .HasIndex(e => new { e.SalesOrderId, e.KitLineNo })
            .IsUnique();

        modelBuilder.Entity<SalesOrderLine>()
            .HasIndex(e => new { e.SalesOrderId, e.LineNo })
            .IsUnique();
    }
}
