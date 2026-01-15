using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Entities;

public class Reservation
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public ReservableItemType ItemType { get; private set; }

    public Guid ItemId { get; private set; }

    public DateTime StartTime { get; private set; }

    public DateTime? EndTime { get; private set; }

    public Guid? OrderId { get; private set; }

    public ReservationStatus Status { get; private set; }

    private Reservation()
    {
    }

    public Reservation(
        Guid id,
        Guid userId,
        ReservableItemType itemType,
        Guid itemId,
        DateTime startTime,
        Guid? orderId = null)
    {
        Id = id;
        UserId = userId;
        ItemType = itemType;
        ItemId = itemId;
        StartTime = startTime;
        EndTime = null;
        OrderId = orderId;
        Status = ReservationStatus.Active;
    }

    public void Complete(DateTime endTime)
    {
        if (Status != ReservationStatus.Active)
        {
            throw new InvalidOperationException("Can only complete an active reservation");
        }

        EndTime = endTime;
        Status = ReservationStatus.Completed;
    }

    public void Cancel()
    {
        if (Status != ReservationStatus.Active)
        {
            throw new InvalidOperationException("Can only cancel an active reservation");
        }

        Status = ReservationStatus.Cancelled;
    }

    public void SetOrderId(Guid orderId)
    {
        OrderId = orderId;
    }

    public decimal CalculateCost(decimal hourlyRate)
    {
        if (EndTime is null)
        {
            return 0;
        }

        TimeSpan duration = EndTime.Value - StartTime;
        decimal hours = (decimal)duration.TotalHours;
        return Math.Ceiling(hours) * hourlyRate;
    }
}
