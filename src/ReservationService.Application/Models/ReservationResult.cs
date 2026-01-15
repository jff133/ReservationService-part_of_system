namespace ReservationService.Application.Models;

public record ReservationResult(
    bool Success,
    string? ErrorMessage,
    ReservationDto? Reservation);
