using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Entities;

public class Hookah
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public decimal Price { get; private set; }

    public HookahType Type { get; private set; }

    public int StockQuantity { get; private set; }

    public decimal HourlyRate { get; private set; }

    public HookahStatus Status { get; private set; }

    private Hookah()
    {
        Name = string.Empty;
    }

    public Hookah(
        Guid id,
        string name,
        decimal price,
        HookahType type,
        int stockQuantity,
        decimal hourlyRate)
    {
        Id = id;
        Name = name;
        Price = price;
        Type = type;
        StockQuantity = stockQuantity;
        HourlyRate = hourlyRate;
        Status = HookahStatus.Available;
    }

    public void SetStatus(HookahStatus status)
    {
        Status = status;
    }

    public void UpdatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative", nameof(price));
        }

        Price = price;
    }

    public void UpdateHourlyRate(decimal hourlyRate)
    {
        if (hourlyRate < 0)
        {
            throw new ArgumentException("Hourly rate cannot be negative", nameof(hourlyRate));
        }

        HourlyRate = hourlyRate;
    }

    public void UpdateStockQuantity(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative", nameof(quantity));
        }

        StockQuantity = quantity;
    }

    public bool IsAvailable()
    {
        return Status == HookahStatus.Available;
    }
}
