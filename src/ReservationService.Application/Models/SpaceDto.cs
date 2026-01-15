using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record SpaceDto(
    Guid Id,
    string Name,
    SpaceType Type,
    decimal HourlyRate,
    SpaceStatus Status);
