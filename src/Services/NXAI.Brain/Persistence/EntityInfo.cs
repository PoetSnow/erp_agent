using Microsoft.EntityFrameworkCore;
using NXAI.Brain.Application.Aggregates;
using NXAI.Infra.Repository.EfCore;
using System.Reflection;

namespace NXAI.Brain.Application.Persistence;

public sealed class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(AiRegulationSnapshot).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiRegulationSnapshot>().ToTable("ai_regulation_snapshot");
        modelBuilder.Entity<AiRegulationActiveIndex>().ToTable("ai_regulation_active_index");
        modelBuilder.Entity<AiConfigPushReceipt>().ToTable("ai_config_push_receipt");
        modelBuilder.Entity<AiDeviceRegistry>(entity =>
        {
            entity.ToTable("ai_device_registry");
            entity.HasKey(x => x.DeviceId);
        });
        modelBuilder.Entity<AiLlmProfile>().ToTable("ai_llm_profile");
    }
}
