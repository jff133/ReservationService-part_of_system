using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record ReservationDto(
    Guid Id,
    Guid UserId,
    ReservableItemType ItemType,
    Guid ItemId,
    DateTime StartTime,
    DateTime? EndTime,
    Guid? OrderId,
    ReservationStatus Status);
