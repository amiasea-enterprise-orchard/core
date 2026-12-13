using HotChocolate.Types;
using Wolverine;

using Amiasea.Tannin.Core.Contract.Queries;
using CartContract = Amiasea.Tannin.Core.Contract.Types.Cart;

namespace Amiasea.Tannin.Core.Operation.Queries;

[QueryType]
public static partial class CartQueries
{
  public static Task<CartContract?> GetCartByIdAsync(
      Guid id,
      IMessageBus bus,
      CancellationToken cancellationToken)
  {
    return bus.InvokeAsync<CartContract?>(
        new GetCartByIdQuery(id),
        cancellationToken);
  }
}