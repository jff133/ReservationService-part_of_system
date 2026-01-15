using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;
using ReservationService.Domain.Repositories;
using ReservationService.Infrastructure.Persistence;

namespace ReservationService.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ReservationDbContext _context;

    public ReservationRepository(ReservationDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .Where(r => r.ItemType == itemType && r.ItemId == itemId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation?> GetActiveByItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .FirstOrDefaultAsync(r => r.ItemType == itemType && r.ItemId == itemId && r.Status == ReservationStatus.Active, cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetActiveReservationsAsync(CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .Where(r => r.Status == ReservationStatus.Active)
            .OrderBy(r => r.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        await _context.Reservations.AddAsync(reservation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        _context.Reservations.Update(reservation);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> HasActiveReservationAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.Reservations
            .AnyAsync(r => r.ItemType == itemType && r.ItemId == itemId && r.Status == ReservationStatus.Active, cancellationToken);
    }
}
