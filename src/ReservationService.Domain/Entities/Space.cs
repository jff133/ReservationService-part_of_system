using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Domain.Entities;

public class Space
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public SpaceType Type { get; private set; }

    public decimal HourlyRate { get; private set; }

    public SpaceStatus Status { get; private set; }

    private Space()
    {
        Name = string.Empty;
    }

    public Space(Guid id, string name, SpaceType type, decimal hourlyRate)
    {
        Id = id;
        Name = name;
        Type = type;
        HourlyRate = hourlyRate;
        Status = SpaceStatus.Available;
    }

    public void SetStatus(SpaceStatus status)
    {
        Status = status;
    }

    public void UpdateHourlyRate(decimal hourlyRate)
    {
        if (hourlyRate < 0)
        {
            throw new ArgumentException("Hourly rate cannot be negative", nameof(hourlyRate));
        }

        HourlyRate = hourlyRate;
    }

    public bool IsAvailable()
    {
        return Status == SpaceStatus.Available;
    }
}
