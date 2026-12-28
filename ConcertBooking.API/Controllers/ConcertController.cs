using ConcertBooking.API.DTOs;
using ConcertBooking.Data.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConcertController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConcertController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/concert
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConcertDto>>> GetAll(CancellationToken cancellationToken)
    {
        var concerts = await _unitOfWork.Concerts.GetAllAsync(cancellationToken);

        var performances = await _unitOfWork.Performances.GetAllAsync(cancellationToken);

        var bookings = await _unitOfWork.Bookings.GetAllAsync(cancellationToken);

        var result = concerts.Select(concert =>
        {
            var performanceIds = performances
                .Where(p => p.ConcertId == concert.Id)
                .Select(p => p.Id)
                .ToHashSet();

            var bookingCount = bookings.Count(b => performanceIds.Contains(b.PerformanceId));

            return new ConcertDto
            {
                Id = concert.Id,
                Title = concert.Title,
                Description = concert.Description,
                NumberOfBookings = bookingCount
            };
        }).ToList();

        return Ok(result);
    }

    // GET: api/concert/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConcertDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var concert = await _unitOfWork.Concerts.GetByIdAsync(id, cancellationToken);

        if (concert == null)
            return NotFound();

        var performances = await _unitOfWork.Performances.GetAllAsync(cancellationToken);

        var bookings = await _unitOfWork.Bookings.GetAllAsync(cancellationToken);

        var performanceIds = performances
            .Where(p => p.ConcertId == concert.Id)
            .Select(p => p.Id)
            .ToHashSet();

        var bookingCount = bookings.Count(b => performanceIds.Contains(b.PerformanceId));

        var result = new ConcertDto
        {
            Id = concert.Id,
            Title = concert.Title,
            Description = concert.Description,
            NumberOfBookings = bookingCount
        };

        return Ok(result);
    }
}
