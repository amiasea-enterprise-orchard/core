
using Amiasea.Tannin.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;

namespace Amiasea.Tannin.Core.Test;

[Collection(ApplicationTestCollection.Name)]
public sealed class CartPageTests
    : IClassFixture<CoreApplicationTestFixture>
{
    private readonly CoreApplicationTestFixture _fixture;

    public CartPageTests(CoreApplicationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CartPage_DisplaysCartItems()
    {
        // Arrange
        var cartId = await CreateCartAsync();

        try
        {
            using var playwright = await Playwright.CreateAsync();

            await using var browser =
                await playwright.Chromium.LaunchAsync();

            var page = await browser.NewPageAsync();

            // Act
            await page.GotoAsync($"{_fixture.Output.Ui}/core/cart?cartId={cartId}");

            // Assert
            await Assertions.Expect(
                page.GetByText("Test Product"))
                .ToBeVisibleAsync();

            await Assertions.Expect(
                page.GetByText("Quantity: 2"))
                .ToBeVisibleAsync();

            await Assertions.Expect(
                page.GetByText("$19.99"))
                .ToBeVisibleAsync();
        }
        finally
        {
            await DeleteCartAsync(cartId);
        }
    }

    [Fact]
    public async Task CartPage_DisplaysEmptyCart()
    {
        // Arrange
        var cartId = await CreateEmptyCartAsync();

        try
        {
            using var playwright = await Playwright.CreateAsync();

            await using var browser =
                await playwright.Chromium.LaunchAsync();

            var page = await browser.NewPageAsync();

            // Act
            await page.GotoAsync($"{_fixture.Output.Ui}/core/cart?cartId={cartId}");

            // Assert
            await Assertions.Expect(
                page.GetByText("This cart is empty."))
                .ToBeVisibleAsync();
        }
        finally
        {
            await DeleteCartAsync(cartId);
        }
    }

    private async Task<Guid> CreateCartAsync()
    {
        await using var context = _fixture.CreateDbContext();

        var cart = new Cart();

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
            Price = 19.99m
        };

        var item = new CartItem
        {
            Id = Guid.NewGuid(),
            CartId = cart.Id,
            ProductId = product.Id,
            Quantity = 2
        };

        cart.Items.Add(item);

        context.Set<Cart>().Add(cart);
        context.Set<Product>().Add(product);

        await context.SaveChangesAsync();

        return cart.Id;
    }

    private async Task<Guid> CreateEmptyCartAsync()
    {
        await using var context = _fixture.CreateDbContext();

        var cart = new Cart();

        context.Set<Cart>().Add(cart);

        await context.SaveChangesAsync();

        return cart.Id;
    }

    private async Task DeleteCartAsync(Guid cartId)
    {
        await using var context = _fixture.CreateDbContext();

        var items = await context.Set<CartItem>()
            .Where(x => x.CartId == cartId)
            .ToListAsync();

        var productIds = items
            .Select(x => x.ProductId)
            .Distinct()
            .ToArray();

        context.Set<CartItem>().RemoveRange(items);

        var cart = await context.Set<Cart>()
            .SingleOrDefaultAsync(x => x.Id == cartId);

        if (cart is not null)
            context.Set<Cart>().Remove(cart);

        var products = await context.Set<Product>()
            .Where(x => productIds.Contains(x.Id))
            .ToListAsync();

        context.Set<Product>().RemoveRange(products);

        await context.SaveChangesAsync();
    }
}
