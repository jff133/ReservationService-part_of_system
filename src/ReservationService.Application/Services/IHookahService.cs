using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Application.Models;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Services;

public interface IHookahService
{
    Task<HookahDto> CreateHookahAsync(CreateHookahRequest request, CancellationToken cancellationToken);

    Task<HookahDto?> GetHookahByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<HookahDto?> GetHookahByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<HookahDto>> GetAllHookahsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<HookahDto>> GetAvailableHookahsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<HookahDto>> GetHookahsByTypeAsync(HookahType type, CancellationToken cancellationToken);

    Task<HookahDto?> UpdateHookahStatusAsync(Guid id, HookahStatus status, CancellationToken cancellationToken);

    Task<bool> DeleteHookahAsync(Guid id, CancellationToken cancellationToken);
}
