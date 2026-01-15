using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record CreateSpaceRequest(
    string Name,
    SpaceType Type,
    decimal HourlyRate);
