using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Amiasea.Tannin.Core.Operation;

namespace Amiasea.Tannin.Core.Api.Extensions;

public sealed class CoreWolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.AddCoreOperations();

        options.Services
            .AddGraphQLServer("Core")
            .AddOperationTypes();
    }
}