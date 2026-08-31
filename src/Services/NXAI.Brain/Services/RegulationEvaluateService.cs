namespace NXAI.Brain.Application.Services;

using NXAI.Brain.Application.Contracts;

public sealed class RegulationEvaluateService(
    RegulationSnapshotResolver snapshotResolver,
    ILlmConstitutionDistiller llmDistiller)
{
    public async Task<RegulationEvaluateResponseDto> EvaluateAsync(
        RegulationEvaluateRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var resolved = await snapshotResolver.ResolveByDeviceIdAsync(request.DeviceId, cancellationToken);
        if (resolved?.Snapshot is null)
        {
            return new RegulationEvaluateResponseDto
            {
                DeviceId = request.DeviceId,
                Message = "未找到可用调理快照",
            };
        }

        var snapshot = resolved.Snapshot;
        if (snapshot.SchemaVersion < 2 || snapshot.Strategy is null)
        {
            return new RegulationEvaluateResponseDto
            {
                DeviceId = request.DeviceId,
                SnapshotId = snapshot.SnapshotId,
                SchemaVersion = snapshot.SchemaVersion,
                Message = "当前快照非 v2 调理策略，请重新发布策略",
            };
        }

        return await EvaluateV2Async(snapshot, request, cancellationToken);
    }

    private async Task<RegulationEvaluateResponseDto> EvaluateV2Async(
        RegulationSnapshotPayloadDto snapshot,
        RegulationEvaluateRequestDto request,
        CancellationToken cancellationToken)
    {
        var strategy = snapshot.Strategy!;
        var facts = request.Facts;

        if (!RegulationRuleEvaluator.IsCapabilitySatisfied(strategy.CapabilityConfig, facts))
        {
            return new RegulationEvaluateResponseDto
            {
                DeviceId = request.DeviceId,
                SnapshotId = snapshot.SnapshotId,
                SchemaVersion = snapshot.SchemaVersion,
                Message = "已完成模态不满足策略能力要求",
            };
        }

        var derived = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (strategy.PipelineType == 4)
        {
            var constitution = await llmDistiller.DistillConstitutionAsync(snapshot, facts, cancellationToken);
            if (!string.IsNullOrWhiteSpace(constitution))
            {
                var outputCode = strategy.LlmConfig?.OutputDimensionCode ?? "constitution_derived";
                derived[outputCode] = constitution;
                facts.Fields[outputCode] = constitution;
            }
        }

        foreach (var rule in snapshot.Rules.OrderBy(x => x.Priority))
        {
            if (!RegulationRuleEvaluator.IsRuleMatched(rule, facts))
            {
                continue;
            }

            var matchedOutputs = RegulationRuleEvaluator.FilterMatchedOutputs(rule.Outputs, facts);
            return new RegulationEvaluateResponseDto
            {
                DeviceId = request.DeviceId,
                SnapshotId = snapshot.SnapshotId,
                SchemaVersion = snapshot.SchemaVersion,
                MatchedRuleId = rule.Id,
                MatchedRuleCode = rule.Code,
                Outputs = RegulationOutputPicker.ExpandPickedOutputs(matchedOutputs, request.DeviceId),
                DerivedFields = derived,
            };
        }

        return new RegulationEvaluateResponseDto
        {
            DeviceId = request.DeviceId,
            SnapshotId = snapshot.SnapshotId,
            SchemaVersion = snapshot.SchemaVersion,
            DerivedFields = derived,
            Message = "无匹配规则",
        };
    }
}
