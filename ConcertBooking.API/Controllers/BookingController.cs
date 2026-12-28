using ConcertBooking.API.DTOs;
using ConcertBooking.Data.Entities;
using ConcertBooking.Data.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public BookingController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll(CancellationToken cancellationToken)
    {
        var bookings = await _unitOfWork.Bookings.GetAllAsync(cancellationToken);

        var result = bookings.Select(booking => new BookingDto
        {
            Id = booking.Id,
            PerformanceId = booking.PerformanceId,
            CustomerName = booking.CustomerName,
            CustomerEmail = booking.CustomerEmail
        }).ToList();

        return Ok(result);
    }

    // GET: api/Booking/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(id, cancellationToken);

        if (booking == null)
            return NotFound();

        var result = new BookingDto
        {
            Id = booking.Id,
            PerformanceId = booking.PerformanceId,
            CustomerName = booking.CustomerName,
            CustomerEmail = booking.CustomerEmail
        };

        return Ok(result);
    }

    // POST: api/Booking
    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingDto dto, CancellationToken cancellationToken)
    {
        // Validate customer name.
        if (string.IsNullOrWhiteSpace(dto.CustomerName))
            return BadRequest("Customer name is required.");

        var customerName = dto.CustomerName.Trim();
        var customerEmail = dto.CustomerEmail?.Trim();

        if (customerName.Length > 100)
            return BadRequest("Customer name is too long.");

        if (string.IsNullOrWhiteSpace(customerEmail))
            return BadRequest("Customer email is required.");

        if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(customerEmail))
            return BadRequest("Invalid email address.");
        

        // Check that the performance exists.
        var performance = await _unitOfWork.Performances.GetByIdAsync(dto.PerformanceId, cancellationToken);

        if (performance == null)
            return BadRequest("The selected performance does not exist.");

        // Prevent bookings for past performances.
        if (performance.DateTime <= DateTime.Now)
            return BadRequest("Cannot book a performance that has already taken place.");

        // Map DTO to entity.
        var booking = new Booking
        {
            PerformanceId = dto.PerformanceId,
            CustomerName = dto.CustomerName.Trim(),
            CustomerEmail = dto.CustomerEmail.Trim()
        };

        await _unitOfWork.Bookings.AddAsync(booking, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Map entity to DTO.
        var result = new BookingDto
        {
            Id = booking.Id,
            PerformanceId = booking.PerformanceId,
            CustomerName = booking.CustomerName,
            CustomerEmail = booking.CustomerEmail
        };

        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, result);
    }

    // DELETE: api/Booking/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(id, cancellationToken);

        if (booking == null)
            return NotFound();

        _unitOfWork.Bookings.Delete(booking);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
