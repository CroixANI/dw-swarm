using Dws.Core;

namespace Dws.Tests;

public class ScaffoldTests
{
    [Fact]
    public void ProductName_IsDws()
    {
        Assert.Equal("dws", ProductInfo.Name);
    }
}
