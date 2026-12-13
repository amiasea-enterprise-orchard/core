using Microsoft.EntityFrameworkCore;

using Amiasea.Tannin.Core.Contract.Queries;
using Amiasea.Tannin.Core.Contract.Types;
using Amiasea.Tannin.Core.Data;

namespace Amiasea.Tannin.Core.Data.Handlers;

public sealed class GetProductByIdQueryHandler(CoreDbContext db)
{
    public async Task<Product?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await db.Products
            .AsNoTracking()
            .Where(product => product.Id == query.Id)
            .Select(product => new Product(
                product.Id,
                product.Name,
                product.Price))
            .SingleOrDefaultAsync(cancellationToken);
    }
}