using Riok.Mapperly.Abstractions;
using ProductEntity = Amiasea.Tannin.Core.Data.Entity.Product;
using ProductContract = Amiasea.Tannin.Core.Contract.Types.Product;

namespace Amiasea.Tannin.Core.Operation.Mapper;

[Mapper]
public static partial class ProductMapper
{
    public static partial ProductContract ToContract(this ProductEntity source);
}