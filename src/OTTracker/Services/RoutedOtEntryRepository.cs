using OTTracker.Domain.Entities;
using OTTracker.Domain.Interfaces;
using OTTracker.Infrastructure.Repositories;

namespace OTTracker.Services;

public sealed class RoutedOtEntryRepository(
    IDataSourceModeService modeService,
    LocalOtEntryRepository localRepository,
    OtEntryRepository supabaseRepository) : IOtEntryRepository
{
    public async Task<IReadOnlyList<OtEntry>> GetAllAsync()
    {
        if (modeService.UseSupabase)
        {
            try
            {
                return await supabaseRepository.GetAllAsync();
            }
            catch
            {
                return await localRepository.GetAllAsync();
            }
        }

        return await localRepository.GetAllAsync();
    }

    public async Task<IReadOnlyList<OtEntry>> GetMonthAsync(int year, int month)
    {
        if (modeService.UseSupabase)
        {
            try
            {
                return await supabaseRepository.GetMonthAsync(year, month);
            }
            catch
            {
                return await localRepository.GetMonthAsync(year, month);
            }
        }

        return await localRepository.GetMonthAsync(year, month);
    }

    public async Task<IReadOnlyList<OtEntry>> GetPeriodAsync(DateTime start, DateTime end)
    {
        if (modeService.UseSupabase)
        {
            try
            {
                return await supabaseRepository.GetPeriodAsync(start, end);
            }
            catch
            {
                return await localRepository.GetPeriodAsync(start, end);
            }
        }

        return await localRepository.GetPeriodAsync(start, end);
    }

    public async Task<IReadOnlyList<OtEntry>> GetRecentAsync(int count)
    {
        if (modeService.UseSupabase)
        {
            try
            {
                return await supabaseRepository.GetRecentAsync(count);
            }
            catch
            {
                return await localRepository.GetRecentAsync(count);
            }
        }

        return await localRepository.GetRecentAsync(count);
    }

    public async Task<OtEntry?> GetByIdAsync(int id)
    {
        if (modeService.UseSupabase)
        {
            try
            {
                return await supabaseRepository.GetByIdAsync(id);
            }
            catch
            {
                return await localRepository.GetByIdAsync(id);
            }
        }

        return await localRepository.GetByIdAsync(id);
    }

    public async Task SaveAsync(OtEntry entry)
    {
        if (modeService.UseSupabase)
        {
            await supabaseRepository.SaveAsync(entry);
            return;
        }

        await localRepository.SaveAsync(entry);
        modeService.SetLocalIsSupabaseSnapshot(false);
    }

    public async Task DeleteAsync(OtEntry entry)
    {
        if (modeService.UseSupabase)
        {
            await supabaseRepository.DeleteAsync(entry);
            return;
        }

        await localRepository.DeleteAsync(entry);
        modeService.SetLocalIsSupabaseSnapshot(false);
    }

    public async Task ClearAsync()
    {
        if (modeService.UseSupabase)
        {
            await supabaseRepository.ClearAsync();
            return;
        }

        await localRepository.ClearAsync();
        modeService.SetLocalIsSupabaseSnapshot(false);
    }
}
