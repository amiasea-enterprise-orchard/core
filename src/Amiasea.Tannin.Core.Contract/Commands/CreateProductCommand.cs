namespace Amiasea.Tannin.Core.Contract.Commands;

public sealed record CreateProductCommand(
    string Name,
    decimal Price);