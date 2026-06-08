using MeteorologicalHub.Application.DTOs;
using MeteorologicalHub.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeteorologicalHub.API.Controllers;

[ApiController]
[Route("api/v1/interpolated-records")]
public class InterpolatedRecordsController : ControllerBase
{
    private readonly IInterpolatedRecordService _service;

    public InterpolatedRecordsController(IInterpolatedRecordService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] InterpolatedRecordFilterDto filter)
    {
        var utc = filter.DateTime.Kind == DateTimeKind.Utc
            ? filter.DateTime
            : filter.DateTime.ToUniversalTime();

        var result = await _service.GetAsync(
            filter.FarmId,
            filter.CropId,
            utc,
            filter.MaxPoints);

        return Ok(result);
    }

    [HttpGet("debug/all")]
    public async Task<IActionResult> GetAll([FromQuery] int maxPoints = 100)
    {
        var result = await _service.GetAllAsync(maxPoints);
        return Ok(result);
    }
}