using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Amiasea.Tannin.Common.Data;
using Amiasea.Tannin.Core.Data;
using Wolverine;

namespace Microsoft.Extensions.DependencyInjection;

public static class DataCoreServiceCollectionExtensions
{
  public static WolverineOptions AddCoreData(this WolverineOptions options)
  {
    options.Discovery.IncludeAssembly(typeof(DataCoreServiceCollectionExtensions).Assembly);

    options.CodeGeneration.AlwaysUseServiceLocationFor<CoreDbContext>();

    options.Services
        .AddOptions<DataCoreOptions>()
        .BindConfiguration("DataCore");

    options.Services.AddDbContext<CoreDbContext>((serviceProvider, options) =>
    {
        var dataOptions = serviceProvider
            .GetRequiredService<IOptions<DataCoreOptions>>()
            .Value;

        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();

        options.UseSqlServer(dataOptions.ConnectionString);

        options.UseReadUncommitted(dataOptions.IsolationLevelReadUncommitted);
    });

    options.Services.AddCoreDataLoaders();

    return options;
  }
}
