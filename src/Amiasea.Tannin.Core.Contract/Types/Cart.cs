namespace Amiasea.Tannin.Core.Contract.Types;

public record Cart(
    Guid Id,
    IReadOnlyList<CartItem> Items);