using ConcertBooking.Data.Context;
using ConcertBooking.Data.Entities;
using ConcertBooking.Data.Repositories;

namespace ConcertBooking.Data.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IRepository<Concert> Concerts { get; }

    public IRepository<Performance> Performances { get; }

    public IRepository<Booking> Bookings { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;

        Concerts = new Repository<Concert>(context);
        Performances = new Repository<Performance>(context);
        Bookings = new Repository<Booking>(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}