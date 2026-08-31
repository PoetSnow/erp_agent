using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository.EfCore;
using NXAI.MasterData.Repository.Entities;
using System.Reflection;

namespace NXAI.MasterData.Repository;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() => [GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().ToTable("md_supplier");
        modelBuilder.Entity<Material>().ToTable("md_material");
        modelBuilder.Entity<MaterialCategory>().ToTable("md_material_category");
        modelBuilder.Entity<Unit>().ToTable("md_unit");
        modelBuilder.Entity<Warehouse>().ToTable("md_warehouse");
        modelBuilder.Entity<ServiceRegion>().ToTable("md_service_region");
        modelBuilder.Entity<AlgorithmProvider>().ToTable("md_algorithm_provider");
        modelBuilder.Entity<AlgorithmConfig>().ToTable("md_algorithm_config");
        modelBuilder.Entity<AsrConfig>().ToTable("md_asr_config");

        modelBuilder.Entity<AlgorithmProvider>()
            .HasIndex(e => e.Code)
            .IsUnique();

        modelBuilder.Entity<AlgorithmConfig>()
            .HasIndex(e => new { e.ServiceRegionId, e.Modality });
    }
}
