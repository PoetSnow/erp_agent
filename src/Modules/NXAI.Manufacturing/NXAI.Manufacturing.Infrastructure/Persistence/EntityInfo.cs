using NXAI.Infra.Repository.EfCore;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;

namespace NXAI.Manufacturing.Infrastructure.Persistence;

/// <summary>Manufacturing 模块 EF 实体与表映射配置。</summary>
public class EntityInfo : AbstractEntityInfo
{
    /// <summary>返回包含 Manufacturing 实体的程序集列表。</summary>
    protected override List<Assembly> GetEntityAssemblies() => [typeof(ProductUnit).Assembly];

    /// <summary>配置 Manufacturing 表名与唯一索引。</summary>
    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkOrder>().ToTable("mfg_work_order");
        modelBuilder.Entity<WorkOrderIssue>().ToTable("mfg_work_order_issue");
        modelBuilder.Entity<WorkOrderIssueLine>().ToTable("mfg_work_order_issue_line");
        modelBuilder.Entity<WorkOrderIssueSerial>().ToTable("mfg_work_order_issue_serial");
        modelBuilder.Entity<WorkOrderReceipt>().ToTable("mfg_work_order_receipt");
        modelBuilder.Entity<MaterialReturn>().ToTable("mfg_material_return");
        modelBuilder.Entity<MaterialReturnLine>().ToTable("mfg_material_return_line");
        modelBuilder.Entity<ProductUnit>().ToTable("mfg_product_unit");
        modelBuilder.Entity<ProductUnitComponent>().ToTable("mfg_product_unit_component");
        modelBuilder.Entity<ProductUnitTest>().ToTable("mfg_product_unit_test");
        modelBuilder.Entity<ProductUnitRework>().ToTable("mfg_product_unit_rework");

        modelBuilder.Entity<MaterialReturnSerial>().ToTable("mfg_material_return_serial");

        modelBuilder.Entity<ProductUnit>()
            .HasIndex(e => e.ProductSn)
            .IsUnique();

        modelBuilder.Entity<WorkOrder>()
            .HasIndex(e => e.WorkOrderNo)
            .IsUnique();

        modelBuilder.Entity<WorkOrderIssue>()
            .HasIndex(e => e.IssueNo)
            .IsUnique();

        modelBuilder.Entity<WorkOrderIssueLine>()
            .HasIndex(e => new { e.WorkOrderIssueId, e.LineNo })
            .IsUnique();

        modelBuilder.Entity<WorkOrderReceipt>()
            .HasIndex(e => e.ReceiptNo)
            .IsUnique();

        modelBuilder.Entity<MaterialReturn>()
            .HasIndex(e => e.ReturnNo)
            .IsUnique();

        modelBuilder.Entity<MaterialReturnLine>()
            .HasIndex(e => new { e.MaterialReturnId, e.LineNo })
            .IsUnique();
    }
}
