using System;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;
using Xunit;

namespace ReservationService.Tests;

public class SpaceTests
{
    [Fact]
    public void Constructor_ShouldCreateSpace_WithCorrectProperties()
    {
        var id = Guid.NewGuid();
        var space = new Space(id, "VIP Room 1", SpaceType.Vip, 500m);

        Assert.Equal(id, space.Id);
        Assert.Equal("VIP Room 1", space.Name);
        Assert.Equal(SpaceType.Vip, space.Type);
        Assert.Equal(500m, space.HourlyRate);
        Assert.Equal(SpaceStatus.Available, space.Status);
    }

    [Fact]
    public void Constructor_ShouldSetInitialStatus_ToAvailable()
    {
        var space = new Space(Guid.NewGuid(), "General Area", SpaceType.General, 200m);

        Assert.Equal(SpaceStatus.Available, space.Status);
    }

    [Fact]
    public void SetStatus_ShouldChangeStatus()
    {
        var space = new Space(Guid.NewGuid(), "VIP Room", SpaceType.Vip, 500m);

        space.SetStatus(SpaceStatus.Occupied);
        Assert.Equal(SpaceStatus.Occupied, space.Status);

        space.SetStatus(SpaceStatus.RequiresCleaning);
        Assert.Equal(SpaceStatus.RequiresCleaning, space.Status);

        space.SetStatus(SpaceStatus.Available);
        Assert.Equal(SpaceStatus.Available, space.Status);
    }

    [Fact]
    public void IsAvailable_WhenStatusIsAvailable_ShouldReturnTrue()
    {
        var space = new Space(Guid.NewGuid(), "General", SpaceType.General, 200m);

        Assert.True(space.IsAvailable());
    }

    [Fact]
    public void IsAvailable_WhenStatusIsOccupied_ShouldReturnFalse()
    {
        var space = new Space(Guid.NewGuid(), "General", SpaceType.General, 200m);
        space.SetStatus(SpaceStatus.Occupied);

        Assert.False(space.IsAvailable());
    }

    [Fact]
    public void IsAvailable_WhenStatusIsRequiresCleaning_ShouldReturnFalse()
    {
        var space = new Space(Guid.NewGuid(), "General", SpaceType.General, 200m);
        space.SetStatus(SpaceStatus.RequiresCleaning);

        Assert.False(space.IsAvailable());
    }

    [Fact]
    public void UpdateHourlyRate_ShouldChangeRate()
    {
        var space = new Space(Guid.NewGuid(), "VIP", SpaceType.Vip, 500m);

        space.UpdateHourlyRate(600m);

        Assert.Equal(600m, space.HourlyRate);
    }

    [Fact]
    public void UpdateHourlyRate_WithNegativeValue_ShouldThrowException()
    {
        var space = new Space(Guid.NewGuid(), "VIP", SpaceType.Vip, 500m);

        Assert.Throws<ArgumentException>(() => space.UpdateHourlyRate(-100m));
    }

    [Theory]
    [InlineData(SpaceType.General)]
    [InlineData(SpaceType.Vip)]
    public void SpaceType_AllTypes_ShouldBeValid(SpaceType type)
    {
        var space = new Space(Guid.NewGuid(), "Test", type, 100m);

        Assert.Equal(type, space.Type);
    }
}
