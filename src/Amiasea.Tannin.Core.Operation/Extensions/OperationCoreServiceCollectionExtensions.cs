using Wolverine;

namespace Microsoft.Extensions.DependencyInjection;


public static class OperationCoreServiceCollectionExtensions
{
    public static WolverineOptions AddCoreOperations(this WolverineOptions options)
    {
        options.AddCoreData();

        return options;
    }
}