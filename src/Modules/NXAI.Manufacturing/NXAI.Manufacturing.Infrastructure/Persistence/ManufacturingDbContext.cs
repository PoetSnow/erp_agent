using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.Manufacturing.Infrastructure.Persistence;

/// <summary>
/// Manufacturing 限界上下文 DbContext（同库隔离 EF 模型）。
/// </summary>
public class ManufacturingDbContext(DbContextOptions<ManufacturingDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
