using ConcertBooking.Data.Entities;
using ConcertBooking.Data.Repositories;

namespace ConcertBooking.Data.UnitOfWork;

public interface IUnitOfWork
{
    IRepository<Concert> Concerts { get; }

    IRepository<Performance> Performances { get; }

    IRepository<Booking> Bookings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}