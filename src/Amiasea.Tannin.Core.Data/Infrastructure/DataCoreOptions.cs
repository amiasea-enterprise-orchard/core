namespace Amiasea.Tannin.Core.Data;

public sealed class DataCoreOptions
{
    public string ConnectionString { get; set; } = string.Empty;

    public bool IsolationLevelReadUncommitted { get; set; } = false;
}