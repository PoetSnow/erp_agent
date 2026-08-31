namespace NXAI.Customer.Domain.Rules;

public static class RegulationTemplateScopeTypes
{
    public const int Global = 1;
    public const int Customer = 2;
}

public static class RegulationTemplateScopeRules
{
    public static string? ValidateScope(int scopeType, long? customerId, bool isDefault)
    {
        return scopeType switch
        {
            RegulationTemplateScopeTypes.Global when customerId.HasValue =>
                "平台默认模板不能指定客户",
            RegulationTemplateScopeTypes.Customer when !customerId.HasValue =>
                "客户专属模板必须指定客户",
            RegulationTemplateScopeTypes.Customer when isDefault =>
                "客户专属模板不能设为平台兜底模板",
            _ => null,
        };
    }
}
