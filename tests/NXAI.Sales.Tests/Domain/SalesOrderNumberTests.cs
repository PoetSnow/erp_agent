using NXAI.Sales.Domain.ValueObjects;

namespace NXAI.Sales.Tests.Domain;

public sealed class SalesOrderNumberTests
{
    [Fact]
    public void Create_FormatsOrderNumber()
    {
        var number = SalesOrderNumber.Create(new DateTime(2026, 5, 27), 42);

        Assert.Equal("SO202605270042", number.Value);
    }

    [Fact]
    public void Create_WhenSequenceOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SalesOrderNumber.Create(DateTime.Now, 0));
    }
}
