using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;

using Amiasea.Tannin.Core.Contract.Queries;
using Amiasea.Tannin.Core.Contract.Types;

namespace Amiasea.Tannin.Core.Data.Handlers;

public sealed class GetProductsQueryHandler(CoreDbContext db)
{
  public async Task<PageConnection<Product>> HandleAsync(
      GetProductsQuery query,
      CancellationToken cancellationToken)
  {
    return await db.Products
        .AsNoTracking()
        .OrderBy(product => product.Id)
        .Select(product => new Product(
            product.Id,
            product.Name,
            product.Price))
        .ToPageAsync(query.Args, cancellationToken);
  }
}