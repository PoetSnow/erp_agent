namespace NXAI.Manufacturing.Domain.Constants;

public static class ProductUnitLifecycleStatuses
{
    public const int Assembling = 1;
    public const int Testing = 2;
    public const int TestFailed = 3;
    public const int Reworking = 4;
    public const int TestPassed = 5;
    public const int Sealed = 6;
    public const int Inbound = 7;
}

public static class ProductUnitComponentTypes
{
    public const int Mainboard = 1;
    public const int Sensor = 2;
}

public static class WorkOrderStatuses
{
    public const int Draft = 1;
    public const int Released = 2;
    public const int InProgress = 3;
    public const int Completed = 4;
    public const int Closed = 5;
    public const int Cancelled = 9;
}

public static class WorkOrderIssueStatuses
{
    public const int Draft = 1;
    public const int Posted = 2;
}

public static class WorkOrderReceiptStatuses
{
    public const int Draft = 1;
    public const int Posted = 2;
}
