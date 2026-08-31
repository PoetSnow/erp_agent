namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>发布调理策略快照至 AI 大脑 Config Store。</summary>
public interface IRegulationPublishService : IAppService
{
    Task<ServiceResult> PublishStrategyAsync(long strategyId, CancellationToken cancellationToken = default);
}
