using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.Devices.Infrastructure.Persistence;

/// <summary>
/// Devices 限界上下文 DbContext。
/// </summary>
public class DeviceDbContext(DbContextOptions<DeviceDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
