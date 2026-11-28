namespace OTTracker.Services;

public sealed class DataSourceModeService : IDataSourceModeService
{
    private const string UseSupabaseKey = "ot_tracker_use_supabase";
    private const string LocalIsSnapshotKey = "ot_tracker_local_is_snapshot";

    public bool UseSupabase => Preferences.Default.Get(UseSupabaseKey, false);

    public Task SetUseSupabaseAsync(bool enabled)
    {
        Preferences.Default.Set(UseSupabaseKey, enabled);
        return Task.CompletedTask;
    }

    public bool LocalIsSupabaseSnapshot => Preferences.Default.Get(LocalIsSnapshotKey, false);

    public void SetLocalIsSupabaseSnapshot(bool value) => Preferences.Default.Set(LocalIsSnapshotKey, value);
}
