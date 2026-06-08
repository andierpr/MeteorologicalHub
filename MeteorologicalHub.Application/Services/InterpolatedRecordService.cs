using MeteorologicalHub.Application.DTOs;
using MeteorologicalHub.Application.Interfaces;
using MeteorologicalHub.Domain.Interfaces;

namespace MeteorologicalHub.Application.Services;

public class InterpolatedRecordService : IInterpolatedRecordService
{
    private readonly IInterpolatedRecordRepository _repository;

    public InterpolatedRecordService(IInterpolatedRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<InterpolatedRecordDto>> GetAsync(
        int farmId,
        int cropId,
        DateTime dateTime,
        int maxPoints)
    {
        var utc = dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : dateTime.ToUniversalTime();

        var data = await _repository.GetAsync(
            farmId,
            cropId,
            utc,
            maxPoints);

        return data.Select(x => new InterpolatedRecordDto
        {
            Id = x.Id,
            FarmId = x.FarmId,
            CropId = x.CropId,
            DateTime = x.DateTime,
            Value = x.Value,
            GridX = x.GridX,
            GridY = x.GridY
        }).ToList();
    }

    public async Task<List<InterpolatedRecordDto>> GetAllAsync(int maxPoints)
    {
        var data = await _repository.GetAllAsync(maxPoints);

        return data.Select(x => new InterpolatedRecordDto
        {
            DateTime = x.DateTime,
            Value = x.Value,
            GridX = x.GridX,
            GridY = x.GridY
        }).ToList();
    }
}