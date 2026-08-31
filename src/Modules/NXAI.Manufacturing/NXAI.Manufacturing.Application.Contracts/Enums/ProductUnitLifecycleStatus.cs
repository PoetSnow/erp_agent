namespace NXAI.Manufacturing.Application.Contracts.Enums;

public enum ProductUnitLifecycleStatus
{
    Assembling = 1,
    Testing = 2,
    TestFailed = 3,
    Reworking = 4,
    TestPassed = 5,
    Sealed = 6,
    Inbound = 7,
}
