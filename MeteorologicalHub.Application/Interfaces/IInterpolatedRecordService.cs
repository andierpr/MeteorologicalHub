using MeteorologicalHub.Application.DTOs;

namespace MeteorologicalHub.Application.Interfaces;

public interface IInterpolatedRecordService
{
    Task<List<InterpolatedRecordDto>> GetAsync(
        int farmId,
        int cropId,
        DateTime dateTime,
        int maxPoints);

    Task<List<InterpolatedRecordDto>> GetAllAsync(int maxPoints);
}