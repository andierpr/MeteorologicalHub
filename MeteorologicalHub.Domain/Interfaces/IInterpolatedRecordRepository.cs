using MeteorologicalHub.Domain.Entities;

namespace MeteorologicalHub.Domain.Interfaces;

public interface IInterpolatedRecordRepository
{
    Task<List<InterpolatedRecord>> GetAsync(
        int farmId,
        int cropId,
        DateTime dateTime,
        int maxPoints);

    Task<List<InterpolatedRecord>> GetAllAsync(int maxPoints);
}