namespace Amiasea.Tannin.Core.Test;

[CollectionDefinition(Name)]
public class ApplicationTestCollection
    : ICollectionFixture<CoreApplicationTestFixture>
{
    public const string Name = "Application Tests";
}