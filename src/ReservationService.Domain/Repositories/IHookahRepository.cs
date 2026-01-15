using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Repositories;

public interface IHookahRepository
{
    Task<Hookah?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Hookah?> GetByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<Hookah>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Hookah>> GetByStatusAsync(HookahStatus status, CancellationToken cancellationToken);

    Task<IReadOnlyList<Hookah>> GetByTypeAsync(HookahType type, CancellationToken cancellationToken);

    Task AddAsync(Hookah hookah, CancellationToken cancellationToken);

    Task UpdateAsync(Hookah hookah, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(string name, CancellationToken cancellationToken);
}
