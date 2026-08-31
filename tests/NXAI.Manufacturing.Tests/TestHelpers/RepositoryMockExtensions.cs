using NXAI.Infra.Repository;
using Moq;
using System.Linq.Expressions;

namespace NXAI.Manufacturing.Tests.TestHelpers;

internal static class RepositoryMockExtensions
{
    public static void SetupFetchAsync<TEntity>(
        this Mock<IEfRepository<TEntity>> repo,
        TEntity? entity,
        bool noTracking = true)
        where TEntity : EfEntity
    {
        repo.Setup(x => x.FetchAsync(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Expression<Func<TEntity, dynamic>>?>(),
                It.IsAny<Expression<Func<TEntity, object>>?>(),
                It.IsAny<bool>(),
                It.IsAny<bool>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
    }

    public static void SetupInsertAsync<TEntity>(this Mock<IEfRepository<TEntity>> repo)
        where TEntity : EfEntity
    {
        repo.Setup(x => x.InsertAsync(It.IsAny<TEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }

    public static void SetupUpdateAsync<TEntity>(this Mock<IEfRepository<TEntity>> repo)
        where TEntity : EfEntity
    {
        repo.Setup(x => x.UpdateAsync(It.IsAny<TEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }

    public static void SetupCountAsync<TEntity>(this Mock<IEfRepository<TEntity>> repo, int count)
        where TEntity : EfEntity
    {
        repo.Setup(x => x.CountAsync(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(count);
    }

    public static void SetupWhereAsync<TEntity>(this Mock<IEfRepository<TEntity>> repo, IEnumerable<TEntity> data)
        where TEntity : EfEntity
    {
        repo.Setup(x => x.Where(It.IsAny<Expression<Func<TEntity, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
            .Returns((Expression<Func<TEntity, bool>> predicate, bool _, bool _) =>
                data.AsQueryable().Where(predicate).AsAsyncQueryable());
    }
}
