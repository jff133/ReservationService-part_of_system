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

public class HookahRepository : IHookahRepository
{
    private readonly ReservationDbContext _context;

    public HookahRepository(ReservationDbContext context)
    {
        _context = context;
    }

    public async Task<Hookah?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Hookahs.FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
    }

    public async Task<Hookah?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Hookahs.FirstOrDefaultAsync(h => h.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Hookah>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Hookahs.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Hookah>> GetByStatusAsync(HookahStatus status, CancellationToken cancellationToken)
    {
        return await _context.Hookahs.Where(h => h.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Hookah>> GetByTypeAsync(HookahType type, CancellationToken cancellationToken)
    {
        return await _context.Hookahs.Where(h => h.Type == type).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Hookah hookah, CancellationToken cancellationToken)
    {
        await _context.Hookahs.AddAsync(hookah, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Hookah hookah, CancellationToken cancellationToken)
    {
        _context.Hookahs.Update(hookah);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Hookah? hookah = await GetByIdAsync(id, cancellationToken);
        if (hookah is not null)
        {
            _context.Hookahs.Remove(hookah);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Hookahs.AnyAsync(h => h.Name == name, cancellationToken);
    }
}
