using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

using Amiasea.Blazor.Contract.Ui;

namespace Amiasea.Tannin.Core.Ui;

public sealed class CoreUiModule : IUiModule
{
    public string DisplayName => "Core";
    public string BaseRoute => "/core";
    public string IconCss => "bi bi-box-seam";
    public int Order => 1;
    public Assembly ComponentAssembly => typeof(CoreUiModule).Assembly;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var graphQlEndpoint = new Uri(
            configuration["Api:GraphQlEndpoint"]
            ?? throw new InvalidOperationException("Api:GraphQlEndpoint is not configured."));

        services
            .AddCoreClient()
            .ConfigureHttpClient(client => client.BaseAddress = graphQlEndpoint);
    }
}
