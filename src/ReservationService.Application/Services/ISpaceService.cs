using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Application.Models;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Services;

public interface ISpaceService
{
    Task<SpaceDto> CreateSpaceAsync(CreateSpaceRequest request, CancellationToken cancellationToken);

    Task<SpaceDto?> GetSpaceByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<SpaceDto?> GetSpaceByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<SpaceDto>> GetAllSpacesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SpaceDto>> GetAvailableSpacesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SpaceDto>> GetSpacesByTypeAsync(SpaceType type, CancellationToken cancellationToken);

    Task<SpaceDto?> UpdateSpaceStatusAsync(Guid id, SpaceStatus status, CancellationToken cancellationToken);

    Task<bool> DeleteSpaceAsync(Guid id, CancellationToken cancellationToken);
}
