namespace NXAI.Brain.Application.Constants;

public static class RegulationScopeTypes
{
    public const int Global = 1;
    public const int Customer = 2;
    public const int Owner = 3;
}

public static class ConfigPushReceiptTypes
{
    public const int RegulationSnapshot = 1;
    public const int DeviceRegistry = 2;
    public const int LlmProfile = 3;
}

public static class ConfigPushReceiptStatus
{
    public const int Accepted = 1;
    public const int Rejected = 2;
    public const int Duplicate = 3;
}
