using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.SupplyChain.Infrastructure.Persistence;

/// <summary>
/// SupplyChain bounded context DbContext (same MySQL database, isolated EF model).
/// </summary>
public class SupplyChainDbContext(DbContextOptions<SupplyChainDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
