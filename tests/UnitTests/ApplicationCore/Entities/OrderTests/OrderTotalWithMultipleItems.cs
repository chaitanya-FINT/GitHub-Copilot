using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.UnitTests.Builders;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.OrderTests;

public class OrderTotalWithMultipleItems
{
    [Fact]
    public void IsCorrectGivenMultipleItems()
    {
        // Arrange
        var builder = new OrderBuilder();
        var items = new List<OrderItem>
        {
            new(builder.TestCatalogItemOrdered, 10m, 2),
            new(builder.TestCatalogItemOrdered, 5.5m, 3)
        };

        var order = builder.WithItems(items);

        // Act
        var result = order.Total();

        // Assert
        Assert.Equal(10m * 2 + 5.5m * 3, result);
    }
}
