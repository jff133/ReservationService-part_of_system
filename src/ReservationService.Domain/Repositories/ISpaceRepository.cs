using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Repositories;

public interface ISpaceRepository
{
    Task<Space?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Space?> GetByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<Space>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Space>> GetByStatusAsync(SpaceStatus status, CancellationToken cancellationToken);

    Task<IReadOnlyList<Space>> GetByTypeAsync(SpaceType type, CancellationToken cancellationToken);

    Task AddAsync(Space space, CancellationToken cancellationToken);

    Task UpdateAsync(Space space, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(string name, CancellationToken cancellationToken);
}
