using NXAI.Infra.IdGenerater.Yitter;

namespace NXAI.Manufacturing.Tests;

public static class TestAssemblyInitializer
{
    static TestAssemblyInitializer()
    {
        try
        {
            IdGenerater.SetWorkerId(1);
        }
        catch (InvalidOperationException)
        {
            // already initialized by another test assembly
        }
    }

    public static void EnsureInitialized() => _ = typeof(TestAssemblyInitializer);
}
