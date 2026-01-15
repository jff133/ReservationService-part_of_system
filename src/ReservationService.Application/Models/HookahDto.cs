using System;
using ReservationService.Domain.Enums;

namespace ReservationService.Application.Models;

public record HookahDto(
    Guid Id,
    string Name,
    decimal Price,
    HookahType Type,
    int StockQuantity,
    decimal HourlyRate,
    HookahStatus Status);
