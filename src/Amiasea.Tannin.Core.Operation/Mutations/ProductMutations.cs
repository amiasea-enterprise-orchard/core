using HotChocolate.Types;
using Wolverine;

using Amiasea.Tannin.Core.Contract.Commands;
using Amiasea.Tannin.Core.Contract.Types;
using ProductEntity = Amiasea.Tannin.Core.Data.Entity.Product;
using Amiasea.Tannin.Core.Operation.Mapper;

namespace Amiasea.Tannin.Core.Operation.Mutations;

[MutationType]
public static partial class ProductMutations
{
  public static async Task<Product> CreateProductAsync(
      string name,
      decimal price,
      IMessageBus bus,
      CancellationToken cancellationToken)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);

    if (price < 0)
    {
      throw new ArgumentOutOfRangeException(
          nameof(price),
          "Product price cannot be negative.");
    }

    // return await bus.InvokeAsync<Product>(
    //     new CreateProductCommand(name, price),
    //     cancellationToken);

    var product = await bus.InvokeAsync<ProductEntity>(
        new CreateProductCommand(name, price),
        cancellationToken);

    return product.ToContract();
  }
}