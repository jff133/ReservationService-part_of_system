using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record CreateHookahRequest(
    string Name,
    decimal Price,
    HookahType Type,
    int StockQuantity,
    decimal HourlyRate);
