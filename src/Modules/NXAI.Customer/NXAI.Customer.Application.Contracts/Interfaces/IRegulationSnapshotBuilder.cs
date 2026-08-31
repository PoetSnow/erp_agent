using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>从 reg_strategy 组装 Brain RegulationSnapshot JSON（schemaVersion=2）。</summary>
public interface IRegulationSnapshotBuilder : IAppService
{
    Task<RegulationSnapshotPayloadDto?> BuildFromStrategyIdAsync(
        long strategyId,
        CancellationToken cancellationToken = default);
}
