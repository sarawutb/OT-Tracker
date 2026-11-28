namespace OTTracker.Services;

public interface IDataSourceModeService
{
    bool UseSupabase { get; }

    Task SetUseSupabaseAsync(bool enabled);

    /// <summary>
    /// True when local SQLite holds an untouched copy of Supabase data (set after a snapshot/sync,
    /// cleared by any local write). Defaults to false, so unknown local data is never discarded silently.
    /// </summary>
    bool LocalIsSupabaseSnapshot { get; }

    void SetLocalIsSupabaseSnapshot(bool value);
}
