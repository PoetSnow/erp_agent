using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.Customer.Infrastructure.Persistence;

/// <summary>
/// Customer 限界上下文 DbContext。
/// </summary>
public class CustomerDbContext(DbContextOptions<CustomerDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
