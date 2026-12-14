using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Aspire.Hosting.ApplicationModel;
using Amiasea.Tannin.Common.Test;
using Amiasea.Tannin.Core.Data;

namespace Amiasea.Tannin.Core.Test;

public sealed record CoreApplicationOutput(
    string Ui,
    string ConnectionString,
    IReadOnlyList<string> DistributedFiles);

public sealed class CoreApplicationTestFixture
    : BaseTestFixture<AppHostEntryPoint, CoreApplicationOutput, CoreDbContext>
{
    private const string WorkflowResourceName = "application";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected override void ConfigureAppHostBuilder(
      IDistributedApplicationTestingBuilder builder,
      IConfiguration configuration)
    {
        base.ConfigureAppHostBuilder(builder, configuration);

        var bundleRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".aspire",
            "bundle");

        var dcpPath = Path.Combine(
            bundleRoot,
            "dcp",
            OperatingSystem.IsWindows() ? "dcp.exe" : "dcp");

        if (File.Exists(dcpPath))
        {
            builder.Configuration["DcpPublisher:CliPath"] = dcpPath;
            builder.Configuration["DcpPublisher:DashboardPath"] =
                Path.Combine(bundleRoot, "dashboard");
        }
    }

    protected override async Task<CoreApplicationOutput> StartWithOutputAsync(
        DistributedApplication app,
        CancellationToken cancellationToken)
    {
        var arguments = new InteractionInputCollection([
            new InteractionInput
            {
                Name = "isolation-level-read-uncommitted",
                InputType = InputType.Boolean,
                Value = "true"
            }
        ]);

        await app.ResourceNotifications.WaitForResourceAsync(
            WorkflowResourceName,
            KnownResourceStates.NotStarted,
            cancellationToken);

        var result = await app.ResourceCommands.ExecuteCommandAsync(
            WorkflowResourceName,
            KnownResourceCommands.StartCommand,
            arguments,
            cancellationToken);

        if (!result.Success)
        {
            throw new InvalidOperationException(
                $"Failed to start '{WorkflowResourceName}' workflow: {result.Message}");
        }

        if (result.Data is null || string.IsNullOrWhiteSpace(result.Data.Value))
        {
            throw new InvalidOperationException(
                $"Workflow '{WorkflowResourceName}' returned no output data.");
        }

        return JsonSerializer.Deserialize<CoreApplicationOutput>(
                   result.Data.Value,
                   JsonOptions)
               ?? throw new InvalidOperationException(
                   $"Failed to deserialize output from '{WorkflowResourceName}'.");
    }

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await app.ResourceCommands.ExecuteCommandAsync(
              WorkflowResourceName,
              KnownResourceCommands.StopCommand,
              cancellationToken);

            if (!result.Success &&
                !result.Message?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new InvalidOperationException(
                    $"Failed to stop '{WorkflowResourceName}' workflow: {result.Message}");
            }
        }
        catch (ObjectDisposedException) {}
    }

    protected override string GetConnectionString(CoreApplicationOutput output) =>
        output.ConnectionString;
}
