using Xunit;

namespace Dsw2025Tpi.UnitTests;

public sealed class Met04ControlledIncidentTests
{
    [Fact]
    public void ControlledProbeReturnsTheExpectedResult()
    {
        var result = 1 + 1 + 1;

        Assert.Equal(2, result);
    }
}
