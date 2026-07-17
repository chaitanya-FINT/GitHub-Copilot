using Microsoft.eShopWeb.UnitTests.Builders;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.OrderTests;

public class OrderTotalWithNoItems
{
    [Fact]
    public void IsZeroWhenOrderHasNoItems()
    {
        // Arrange
        var order = new OrderBuilder().WithNoItems();

        // Act
        var result = order.Total();

        // Assert
        Assert.Equal(0m, result);
    }
}
