using NXAI.Customer.Domain.Rules;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationEntitlementQuotaValidator(IRegulationEntitlementGrantService grantService)
{
    public async Task<ProblemDetails?> ValidateBundleAsync(
        Domain.Aggregates.RegulationStrategy strategy,
        RegulationStrategyBundleSaveDto bundle,
        CancellationToken cancellationToken = default)
    {
        var specResult = await ResolveEffectiveSpecAsync(strategy);
        if (specResult.Problem is not null)
        {
            return specResult.Problem;
        }

        if (specResult.Spec is null)
        {
            return null;
        }

        var allowedModes = BuildAllowedModes(specResult.Spec);

        foreach (var rule in bundle.Rules.Where(x => x.Status))
        {
            foreach (var output in rule.Outputs.Where(x => x.Status))
            {
                var problem = ValidateProductOutput(output, specResult.Spec, allowedModes);
                if (problem is not null)
                {
                    return problem;
                }
            }
        }

        return null;
    }

    private async Task<(RegulationEntitlementSpecDto? Spec, ProblemDetails? Problem)> ResolveEffectiveSpecAsync(
        Domain.Aggregates.RegulationStrategy strategy)
    {
        if (strategy.ScopeType == RegulationTemplateScopeTypes.Global)
        {
            var platform = await grantService.GetEffectiveForPlatformAsync();
            if (!platform.HasPaidEntitlement)
            {
                return (null, Problem(
                    HttpStatusCode.BadRequest,
                    "请先在「收费包」页面配置并启用平台默认权益 SKU"));
            }

            return (platform.EntitlementSpec, null);
        }

        if (strategy.ScopeType != RegulationTemplateScopeTypes.Customer || !strategy.CustomerId.HasValue)
        {
            return (null, null);
        }

        var effective = await grantService.GetEffectiveForCustomerAsync(strategy.CustomerId.Value);
        if (!effective.HasPaidEntitlement)
        {
            return (null, Problem(
                HttpStatusCode.BadRequest,
                "未购买调理权益，无法保存客户专属推荐方案。请先在「权益订单」手动开单。"));
        }

        return (effective.EntitlementSpec, null);
    }

    private static HashSet<string> BuildAllowedModes(RegulationEntitlementSpecDto spec)
    {
        var allowedModes = new HashSet<string>(
            spec.AllowedPickModes?.Select(x => x.Trim().ToLowerInvariant()) ?? [],
            StringComparer.OrdinalIgnoreCase);
        if (allowedModes.Count == 0)
        {
            allowedModes.Add("random");
        }

        return allowedModes;
    }

    private static ProblemDetails? ValidateProductOutput(
        RegulationRuleOutputBundleSaveDto output,
        RegulationEntitlementSpecDto spec,
        HashSet<string> allowedModes)
    {
        if (output.ItemType != RegulationTemplateItemType.Product)
        {
            return null;
        }

        var preset = RegulationJsonSerializer.DeserializeOutputPreset(output.PresetJson);
        var pool = preset.ProductPool ?? [];
        if (pool.Count == 0)
        {
            return null;
        }

        if (!spec.AllowCustomPool && pool.Count > 1)
        {
            return Problem(HttpStatusCode.BadRequest, $"「{output.MatchValue}」产品池不允许自配多条，当前套餐未开放自定义产品池");
        }

        if (pool.Count > spec.MaxPoolSizePerCell)
        {
            return Problem(
                HttpStatusCode.BadRequest,
                $"「{output.MatchValue}」产品池 {pool.Count} 条，超过当前权益上限 {spec.MaxPoolSizePerCell} 条/格");
        }

        var pickCount = preset.PickPolicy?.PickCount ?? 1;
        if (pickCount > spec.MaxPickCount)
        {
            return Problem(
                HttpStatusCode.BadRequest,
                $"「{output.MatchValue}」随机输出 {pickCount} 条，超过当前权益上限 {spec.MaxPickCount} 条");
        }

        if (pickCount > pool.Count)
        {
            return Problem(
                HttpStatusCode.BadRequest,
                $"「{output.MatchValue}」随机条数 {pickCount} 不能大于产品池 {pool.Count} 条");
        }

        var mode = (preset.PickPolicy?.Mode ?? "random").Trim().ToLowerInvariant();
        if (!allowedModes.Contains(mode))
        {
            return Problem(
                HttpStatusCode.BadRequest,
                $"「{output.MatchValue}」抽样模式「{mode}」不在当前套餐允许范围：{string.Join("、", allowedModes)}");
        }

        if (pool.Any(x => x.Weight > 1) && !spec.AllowWeight)
        {
            return Problem(HttpStatusCode.BadRequest, $"「{output.MatchValue}」当前套餐不允许配置产品权重");
        }

        return null;
    }

    private static ProblemDetails Problem(HttpStatusCode status, string detail) =>
        new() { Status = (int)status, Detail = detail };
}
