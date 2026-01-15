namespace ReservationService.Application.Models;

public record CompleteReservationResult(
    bool Success,
    string? ErrorMessage,
    ReservationDto? Reservation,
    decimal? TotalCost);
