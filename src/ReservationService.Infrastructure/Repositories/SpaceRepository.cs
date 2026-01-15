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

public class SpaceRepository : ISpaceRepository
{
    private readonly ReservationDbContext _context;

    public SpaceRepository(ReservationDbContext context)
    {
        _context = context;
    }

    public async Task<Space?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Spaces.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Space?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Spaces.FirstOrDefaultAsync(s => s.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Space>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Spaces.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Space>> GetByStatusAsync(SpaceStatus status, CancellationToken cancellationToken)
    {
        return await _context.Spaces.Where(s => s.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Space>> GetByTypeAsync(SpaceType type, CancellationToken cancellationToken)
    {
        return await _context.Spaces.Where(s => s.Type == type).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Space space, CancellationToken cancellationToken)
    {
        await _context.Spaces.AddAsync(space, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Space space, CancellationToken cancellationToken)
    {
        _context.Spaces.Update(space);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Space? space = await GetByIdAsync(id, cancellationToken);
        if (space is not null)
        {
            _context.Spaces.Remove(space);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Spaces.AnyAsync(s => s.Name == name, cancellationToken);
    }
}
