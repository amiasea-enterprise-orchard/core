using Microsoft.EntityFrameworkCore;

using Amiasea.Tannin.Core.Contract.Queries;
using Amiasea.Tannin.Core.Contract.Types;
using Amiasea.Tannin.Core.Data;

using CartContract = Amiasea.Tannin.Core.Contract.Types.Cart;
using CartItemContract = Amiasea.Tannin.Core.Contract.Types.CartItem;
using ProductContract = Amiasea.Tannin.Core.Contract.Types.Product;

namespace Amiasea.Tannin.Core.Data.Handlers;

public sealed class GetCartByIdQueryHandler(CoreDbContext db)
{
    public async Task<CartContract?> HandleAsync(
        GetCartByIdQuery query,
        CancellationToken cancellationToken)
    {
        var cart = await db.Carts
            .AsNoTracking()
            .Include(cart => cart.Items)
            .SingleOrDefaultAsync(
                cart => cart.Id == query.Id,
                cancellationToken);

        if (cart is null)
        {
            return null;
        }

        var productIds = cart.Items
            .Select(item => item.ProductId)
            .Distinct()
            .ToArray();

        var products = await db.Products
            .AsNoTracking()
            .Where(product => productIds.Contains(product.Id))
            .Select(product => new ProductContract(
                product.Id,
                product.Name,
                product.Price))
            .ToDictionaryAsync(
                product => product.Id,
                cancellationToken);

        var items = cart.Items
            .Select(item =>
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    throw new InvalidOperationException(
                        $"Product '{item.ProductId}' referenced by cart '{cart.Id}' was not found.");
                }

                return new CartItemContract(product, item.Quantity);
            })
            .ToArray();

        return new CartContract(cart.Id, items);
    }
}