using ConcertBooking.API.DTOs;
using ConcertBooking.Data.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerformanceController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public PerformanceController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/Performance
    // GET: api/Performance?concertId=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PerformanceDto>>> GetAll([FromQuery] int? concertId, CancellationToken cancellationToken)
    {
        var performances = concertId.HasValue? await _unitOfWork.Performances.FindAsync(
            p => p.ConcertId == concertId.Value, cancellationToken) : await _unitOfWork.Performances.GetAllAsync(cancellationToken);

        var bookings = await _unitOfWork.Bookings.GetAllAsync(cancellationToken);

        var bookingCounts = bookings
            .GroupBy(b => b.PerformanceId)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = performances.Select(performance => new PerformanceDto
            {
                Id = performance.Id,
                DateTime = performance.DateTime,
                Location = performance.Location,
                ConcertId = performance.ConcertId,
                NumberOfBookings = bookingCounts.GetValueOrDefault(performance.Id)
            }).ToList();

        return Ok(result);
    }

    // GET: api/Performance/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PerformanceDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var performance = await _unitOfWork.Performances.GetByIdAsync(id, cancellationToken);

        if (performance == null)
            return NotFound();

        var bookings = await _unitOfWork.Bookings.FindAsync(b => b.PerformanceId == id, cancellationToken);

        var result = new PerformanceDto
        {
            Id = performance.Id,
            DateTime = performance.DateTime,
            Location = performance.Location,
            ConcertId = performance.ConcertId,
            NumberOfBookings = bookings.Count
        };

        return Ok(result);
    }
}
