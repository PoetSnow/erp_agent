using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository;
using NXAI.Infra.Repository.EfCore.MySql;

namespace NXAI.Product.Infrastructure.Persistence;

/// <summary>
/// Product 限界上下文 DbContext。
/// </summary>
public class ProductDbContext(DbContextOptions<ProductDbContext> options, EntityInfo entityInfo, Operater operater)
    : MySqlDbContext(options, entityInfo, operater)
{
}
