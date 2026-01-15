using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Repositories;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Reservation>> GetByItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken);

    Task<Reservation?> GetActiveByItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Reservation>> GetActiveReservationsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken);

    Task AddAsync(Reservation reservation, CancellationToken cancellationToken);

    Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken);

    Task<bool> HasActiveReservationAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken);
}
