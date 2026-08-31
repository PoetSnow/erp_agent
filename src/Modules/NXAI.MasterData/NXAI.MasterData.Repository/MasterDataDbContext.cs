using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.MasterData.Repository;

/// <summary>
/// MasterData bounded context DbContext (same MySQL database, isolated EF model).
/// </summary>
public class MasterDataDbContext(DbContextOptions<MasterDataDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
