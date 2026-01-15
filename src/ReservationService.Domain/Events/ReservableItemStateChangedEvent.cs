using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Events;

public record ReservableItemStateChangedEvent(
    ReservableItemType ItemType,
    Guid ItemId,
    string ItemName,
    string OldStatus,
    string NewStatus,
    DateTime Timestamp);
