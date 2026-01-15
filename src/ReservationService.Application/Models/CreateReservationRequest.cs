using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record CreateReservationRequest(
    Guid UserId,
    ReservableItemType ItemType,
    Guid ItemId,
    Guid? OrderId);
