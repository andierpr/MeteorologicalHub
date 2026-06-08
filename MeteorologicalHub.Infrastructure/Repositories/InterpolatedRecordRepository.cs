using MeteorologicalHub.Domain.Entities;
using MeteorologicalHub.Domain.Interfaces;
using MeteorologicalHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MeteorologicalHub.Infrastructure.Repositories;

public class InterpolatedRecordRepository : IInterpolatedRecordRepository
{
    private readonly AppDbContext _context;

    public InterpolatedRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<InterpolatedRecord>> GetAsync(
     int farmId,
     int cropId,
     DateTime dateTime,
     int maxPoints)
    {
        var utc = dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : dateTime.ToUniversalTime();

        var start = new DateTime(utc.Year, utc.Month, utc.Day, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddDays(1);

        return await _context.InterpolatedRecords
            .AsNoTracking()
            .Where(x =>
                x.FarmId == farmId &&
                x.CropId == cropId &&
                x.DateTime >= start &&
                x.DateTime < end)
            .OrderBy(x => x.DateTime)
            .Take(maxPoints)
            .ToListAsync();
    }

    public async Task<List<InterpolatedRecord>> GetAllAsync(int maxPoints)
    {
        return await _context.InterpolatedRecords
            .AsNoTracking()
            .OrderByDescending(x => x.DateTime)
            .Take(maxPoints)
            .ToListAsync();
    }
}