using System;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;
using Xunit;

namespace ReservationService.Tests;

public class ReservationTests
{
    [Fact]
    public void Constructor_ShouldCreateReservation_WithCorrectProperties()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var startTime = DateTime.UtcNow;

        var reservation = new Reservation(id, userId, ReservableItemType.Space, itemId, startTime, orderId);

        Assert.Equal(id, reservation.Id);
        Assert.Equal(userId, reservation.UserId);
        Assert.Equal(ReservableItemType.Space, reservation.ItemType);
        Assert.Equal(itemId, reservation.ItemId);
        Assert.Equal(startTime, reservation.StartTime);
        Assert.Equal(orderId, reservation.OrderId);
        Assert.Equal(ReservationStatus.Active, reservation.Status);
        Assert.Null(reservation.EndTime);
    }

    [Fact]
    public void Constructor_WithoutOrderId_ShouldSetOrderIdToNull()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Hookah,
            Guid.NewGuid(),
            DateTime.UtcNow);

        Assert.Null(reservation.OrderId);
    }

    [Fact]
    public void Constructor_ShouldSetInitialStatus_ToActive()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            DateTime.UtcNow);

        Assert.Equal(ReservationStatus.Active, reservation.Status);
    }

    [Fact]
    public void Complete_ShouldSetStatusToCompleted_AndSetEndTime()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(-2));

        var endTime = DateTime.UtcNow;
        reservation.Complete(endTime);

        Assert.Equal(ReservationStatus.Completed, reservation.Status);
        Assert.Equal(endTime, reservation.EndTime);
    }

    [Fact]
    public void Complete_WhenNotActive_ShouldThrowException()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            DateTime.UtcNow);

        reservation.Cancel();

        Assert.Throws<InvalidOperationException>(() => reservation.Complete(DateTime.UtcNow));
    }

    [Fact]
    public void Cancel_ShouldSetStatusToCancelled()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Hookah,
            Guid.NewGuid(),
            DateTime.UtcNow);

        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }

    [Fact]
    public void Cancel_WhenNotActive_ShouldThrowException()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Hookah,
            Guid.NewGuid(),
            DateTime.UtcNow);

        reservation.Complete(DateTime.UtcNow);

        Assert.Throws<InvalidOperationException>(() => reservation.Cancel());
    }

    [Fact]
    public void SetOrderId_ShouldSetOrderId()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            DateTime.UtcNow);

        var orderId = Guid.NewGuid();
        reservation.SetOrderId(orderId);

        Assert.Equal(orderId, reservation.OrderId);
    }

    [Fact]
    public void CalculateCost_ForOneHour_ShouldReturnHourlyRate()
    {
        var startTime = DateTime.UtcNow.AddHours(-1);
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            startTime);

        reservation.Complete(startTime.AddHours(1));
        decimal hourlyRate = 500m;

        decimal cost = reservation.CalculateCost(hourlyRate);

        Assert.Equal(500m, cost);
    }

    [Fact]
    public void CalculateCost_ForTwoHours_ShouldReturnDoubleHourlyRate()
    {
        var startTime = DateTime.UtcNow.AddHours(-2);
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            startTime);

        reservation.Complete(startTime.AddHours(2));
        decimal hourlyRate = 500m;

        decimal cost = reservation.CalculateCost(hourlyRate);

        Assert.Equal(1000m, cost);
    }

    [Fact]
    public void CalculateCost_ForPartialHour_ShouldRoundUpToNextHour()
    {
        var startTime = DateTime.UtcNow.AddMinutes(-90);
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            startTime);

        reservation.Complete(startTime.AddMinutes(90));
        decimal hourlyRate = 500m;

        decimal cost = reservation.CalculateCost(hourlyRate);

        Assert.Equal(1000m, cost);
    }

    [Fact]
    public void CalculateCost_For30Minutes_ShouldChargeOneHour()
    {
        var startTime = DateTime.UtcNow.AddMinutes(-30);
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Hookah,
            Guid.NewGuid(),
            startTime);

        reservation.Complete(startTime.AddMinutes(30));
        decimal hourlyRate = 300m;

        decimal cost = reservation.CalculateCost(hourlyRate);

        Assert.Equal(300m, cost);
    }

    [Fact]
    public void CalculateCost_WhenNotCompleted_ShouldReturnZero()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            DateTime.UtcNow);

        decimal cost = reservation.CalculateCost(500m);

        Assert.Equal(0m, cost);
    }

    [Theory]
    [InlineData(ReservableItemType.Space)]
    [InlineData(ReservableItemType.Hookah)]
    public void ReservableItemType_AllTypes_ShouldBeValid(ReservableItemType itemType)
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            itemType,
            Guid.NewGuid(),
            DateTime.UtcNow);

        Assert.Equal(itemType, reservation.ItemType);
    }

    [Fact]
    public void CalculateCost_For3Hours15Minutes_ShouldCharge4Hours()
    {
        var startTime = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var endTime = new DateTime(2024, 1, 1, 13, 15, 0, DateTimeKind.Utc);

        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReservableItemType.Space,
            Guid.NewGuid(),
            startTime);

        reservation.Complete(endTime);
        decimal hourlyRate = 200m;

        decimal cost = reservation.CalculateCost(hourlyRate);

        Assert.Equal(800m, cost);
    }
}
