using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.Infrastructure.Data;
using Xunit;

namespace Microsoft.eShopWeb.IntegrationTests.Repositories.OrderRepositoryTests;

public class GetByIdReturnsNullWhenOrderDoesNotExist
{
    private readonly CatalogContext _catalogContext;
    private readonly EfRepository<Order> _orderRepository;

    public GetByIdReturnsNullWhenOrderDoesNotExist()
    {
        var dbOptions = new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase(databaseName: $"TestCatalog_{Guid.NewGuid()}")
            .Options;
        _catalogContext = new CatalogContext(dbOptions);
        _orderRepository = new EfRepository<Order>(_catalogContext);
    }

    [Fact]
    public async Task ReturnsNullWhenOrderDoesNotExist()
    {
        // Arrange
        var missingOrderId = 999999;

        // Act
        var result = await _orderRepository.GetByIdAsync(missingOrderId, TestContext.Current.CancellationToken);

        // Assert
        Assert.Null(result);
    }
}
