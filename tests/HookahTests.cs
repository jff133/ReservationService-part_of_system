using System;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;
using Xunit;

namespace ReservationService.Tests;

public class HookahTests
{
    [Fact]
    public void Constructor_ShouldCreateHookah_WithCorrectProperties()
    {
        var id = Guid.NewGuid();
        var hookah = new Hookah(id, "Premium Gold", 1500m, HookahType.Premium, 10, 300m);

        Assert.Equal(id, hookah.Id);
        Assert.Equal("Premium Gold", hookah.Name);
        Assert.Equal(1500m, hookah.Price);
        Assert.Equal(HookahType.Premium, hookah.Type);
        Assert.Equal(10, hookah.StockQuantity);
        Assert.Equal(300m, hookah.HourlyRate);
        Assert.Equal(HookahStatus.Available, hookah.Status);
    }

    [Fact]
    public void Constructor_ShouldSetInitialStatus_ToAvailable()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);

        Assert.Equal(HookahStatus.Available, hookah.Status);
    }

    [Fact]
    public void SetStatus_ShouldChangeStatus()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Luxury", 3000m, HookahType.Luxury, 5, 500m);

        hookah.SetStatus(HookahStatus.Occupied);
        Assert.Equal(HookahStatus.Occupied, hookah.Status);

        hookah.SetStatus(HookahStatus.RequiresCleaning);
        Assert.Equal(HookahStatus.RequiresCleaning, hookah.Status);

        hookah.SetStatus(HookahStatus.Available);
        Assert.Equal(HookahStatus.Available, hookah.Status);
    }

    [Fact]
    public void IsAvailable_WhenStatusIsAvailable_ShouldReturnTrue()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);

        Assert.True(hookah.IsAvailable());
    }

    [Fact]
    public void IsAvailable_WhenStatusIsOccupied_ShouldReturnFalse()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);
        hookah.SetStatus(HookahStatus.Occupied);

        Assert.False(hookah.IsAvailable());
    }

    [Fact]
    public void IsAvailable_WhenStatusIsRequiresCleaning_ShouldReturnFalse()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);
        hookah.SetStatus(HookahStatus.RequiresCleaning);

        Assert.False(hookah.IsAvailable());
    }

    [Fact]
    public void UpdatePrice_ShouldChangePrice()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Premium", 1500m, HookahType.Premium, 10, 300m);

        hookah.UpdatePrice(1800m);

        Assert.Equal(1800m, hookah.Price);
    }

    [Fact]
    public void UpdatePrice_WithNegativeValue_ShouldThrowException()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Premium", 1500m, HookahType.Premium, 10, 300m);

        Assert.Throws<ArgumentException>(() => hookah.UpdatePrice(-100m));
    }

    [Fact]
    public void UpdateHourlyRate_ShouldChangeRate()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Luxury", 3000m, HookahType.Luxury, 5, 500m);

        hookah.UpdateHourlyRate(600m);

        Assert.Equal(600m, hookah.HourlyRate);
    }

    [Fact]
    public void UpdateStockQuantity_ShouldChangeQuantity()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);

        hookah.UpdateStockQuantity(25);

        Assert.Equal(25, hookah.StockQuantity);
    }

    [Fact]
    public void UpdateStockQuantity_WithNegativeValue_ShouldThrowException()
    {
        var hookah = new Hookah(Guid.NewGuid(), "Standard", 500m, HookahType.Standard, 20, 150m);

        Assert.Throws<ArgumentException>(() => hookah.UpdateStockQuantity(-5));
    }

    [Theory]
    [InlineData(HookahType.Standard)]
    [InlineData(HookahType.Premium)]
    [InlineData(HookahType.Luxury)]
    public void HookahType_AllTypes_ShouldBeValid(HookahType type)
    {
        var hookah = new Hookah(Guid.NewGuid(), "Test", 100m, type, 10, 100m);

        Assert.Equal(type, hookah.Type);
    }
}
