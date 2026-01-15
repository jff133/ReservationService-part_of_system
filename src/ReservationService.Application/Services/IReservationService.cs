using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Application.Models;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Services;

public interface IReservationService
{
    Task<ReservationResult> CreateReservationAsync(CreateReservationRequest request, CancellationToken cancellationToken);

    Task<ReservationDto?> GetReservationByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReservationDto>> GetUserReservationsAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReservationDto>> GetActiveReservationsAsync(CancellationToken cancellationToken);

    Task<ReservationDto?> GetActiveReservationForItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken);

    Task<CompleteReservationResult> CompleteReservationAsync(Guid id, CancellationToken cancellationToken);

    Task<ReservationResult> CancelReservationAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> IsItemAvailableAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken);
}
