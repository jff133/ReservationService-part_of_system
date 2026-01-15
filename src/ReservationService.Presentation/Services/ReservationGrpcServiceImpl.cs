using System;
using System.Globalization;
using System.Threading.Tasks;
using Grpc.Core;
using ReservationService.Application.Services;
using ReservationService.Presentation.Grpc;
using AppModels = ReservationService.Application.Models;

namespace ReservationService.Presentation.Services;

public class ReservationGrpcServiceImpl : ReservationGrpcService.ReservationGrpcServiceBase
{
    private readonly ISpaceService _spaceService;
    private readonly IHookahService _hookahService;
    private readonly IReservationService _reservationService;

    public ReservationGrpcServiceImpl(
        ISpaceService spaceService,
        IHookahService hookahService,
        IReservationService reservationService)
    {
        _spaceService = spaceService;
        _hookahService = hookahService;
        _reservationService = reservationService;
    }

    public override async Task<SpaceResponse> CreateSpace(CreateSpaceRequest request, ServerCallContext context)
    {
        try
        {
            AppModels.CreateSpaceRequest appRequest = new AppModels.CreateSpaceRequest(
                request.Name,
                FromProtoSpaceType(request.Type),
                decimal.Parse(request.HourlyRate, CultureInfo.InvariantCulture));

            AppModels.SpaceDto space = await _spaceService.CreateSpaceAsync(appRequest, context.CancellationToken);
            return new SpaceResponse { Space = ToProtoSpace(space), Success = true };
        }
        catch (InvalidOperationException ex)
        {
            return new SpaceResponse { Success = false, ErrorMessage = ex.Message };
        }
    }

    public override async Task<SpaceResponse> GetSpace(GetSpaceRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new SpaceResponse { Success = false, ErrorMessage = "Invalid space ID format" };
        }

        AppModels.SpaceDto? space = await _spaceService.GetSpaceByIdAsync(id, context.CancellationToken);
        if (space is null)
        {
            return new SpaceResponse { Success = false, ErrorMessage = "Space not found" };
        }

        return new SpaceResponse { Space = ToProtoSpace(space), Success = true };
    }

    public override async Task<GetAllSpacesResponse> GetAllSpaces(GetAllSpacesRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.SpaceDto> spaces = await _spaceService.GetAllSpacesAsync(context.CancellationToken);
        GetAllSpacesResponse response = new GetAllSpacesResponse();
        foreach (AppModels.SpaceDto space in spaces)
        {
            response.Spaces.Add(ToProtoSpace(space));
        }

        return response;
    }

    public override async Task<GetAllSpacesResponse> GetAvailableSpaces(GetAvailableSpacesRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.SpaceDto> spaces = await _spaceService.GetAvailableSpacesAsync(context.CancellationToken);
        GetAllSpacesResponse response = new GetAllSpacesResponse();
        foreach (AppModels.SpaceDto space in spaces)
        {
            response.Spaces.Add(ToProtoSpace(space));
        }

        return response;
    }

    public override async Task<SpaceResponse> UpdateSpaceStatus(UpdateSpaceStatusRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new SpaceResponse { Success = false, ErrorMessage = "Invalid space ID format" };
        }

        AppModels.SpaceDto? space = await _spaceService.UpdateSpaceStatusAsync(id, FromProtoSpaceStatus(request.Status), context.CancellationToken);
        if (space is null)
        {
            return new SpaceResponse { Success = false, ErrorMessage = "Space not found" };
        }

        return new SpaceResponse { Space = ToProtoSpace(space), Success = true };
    }

    public override async Task<HookahResponse> CreateHookah(CreateHookahRequest request, ServerCallContext context)
    {
        try
        {
            AppModels.CreateHookahRequest appRequest = new AppModels.CreateHookahRequest(
                request.Name,
                decimal.Parse(request.Price, CultureInfo.InvariantCulture),
                FromProtoHookahType(request.Type),
                request.StockQuantity,
                decimal.Parse(request.HourlyRate, CultureInfo.InvariantCulture));

            AppModels.HookahDto hookah = await _hookahService.CreateHookahAsync(appRequest, context.CancellationToken);
            return new HookahResponse { Hookah = ToProtoHookah(hookah), Success = true };
        }
        catch (InvalidOperationException ex)
        {
            return new HookahResponse { Success = false, ErrorMessage = ex.Message };
        }
    }

    public override async Task<HookahResponse> GetHookah(GetHookahRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new HookahResponse { Success = false, ErrorMessage = "Invalid hookah ID format" };
        }

        AppModels.HookahDto? hookah = await _hookahService.GetHookahByIdAsync(id, context.CancellationToken);
        if (hookah is null)
        {
            return new HookahResponse { Success = false, ErrorMessage = "Hookah not found" };
        }

        return new HookahResponse { Hookah = ToProtoHookah(hookah), Success = true };
    }

    public override async Task<GetAllHookahsResponse> GetAllHookahs(GetAllHookahsRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.HookahDto> hookahs = await _hookahService.GetAllHookahsAsync(context.CancellationToken);
        GetAllHookahsResponse response = new GetAllHookahsResponse();
        foreach (AppModels.HookahDto hookah in hookahs)
        {
            response.Hookahs.Add(ToProtoHookah(hookah));
        }

        return response;
    }

    public override async Task<GetAllHookahsResponse> GetAvailableHookahs(GetAvailableHookahsRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.HookahDto> hookahs = await _hookahService.GetAvailableHookahsAsync(context.CancellationToken);
        GetAllHookahsResponse response = new GetAllHookahsResponse();
        foreach (AppModels.HookahDto hookah in hookahs)
        {
            response.Hookahs.Add(ToProtoHookah(hookah));
        }

        return response;
    }

    public override async Task<HookahResponse> UpdateHookahStatus(UpdateHookahStatusRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new HookahResponse { Success = false, ErrorMessage = "Invalid hookah ID format" };
        }

        AppModels.HookahDto? hookah = await _hookahService.UpdateHookahStatusAsync(id, FromProtoHookahStatus(request.Status), context.CancellationToken);
        if (hookah is null)
        {
            return new HookahResponse { Success = false, ErrorMessage = "Hookah not found" };
        }

        return new HookahResponse { Hookah = ToProtoHookah(hookah), Success = true };
    }

    public override async Task<ReservationResponse> CreateReservation(CreateReservationRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Invalid user ID format" };
        }

        if (!Guid.TryParse(request.ItemId, out Guid itemId))
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Invalid item ID format" };
        }

        Guid? orderId = null;
        if (request.HasOrderId && Guid.TryParse(request.OrderId, out Guid parsedOrderId))
        {
            orderId = parsedOrderId;
        }

        AppModels.CreateReservationRequest appRequest = new AppModels.CreateReservationRequest(
            userId,
            FromProtoItemType(request.ItemType),
            itemId,
            orderId);

        AppModels.ReservationResult result = await _reservationService.CreateReservationAsync(appRequest, context.CancellationToken);
        if (!result.Success)
        {
            return new ReservationResponse { Success = false, ErrorMessage = result.ErrorMessage };
        }

        return new ReservationResponse { Reservation = ToProtoReservation(result.Reservation!), Success = true };
    }

    public override async Task<ReservationResponse> GetReservation(GetReservationRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Invalid reservation ID format" };
        }

        AppModels.ReservationDto? reservation = await _reservationService.GetReservationByIdAsync(id, context.CancellationToken);
        if (reservation is null)
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Reservation not found" };
        }

        return new ReservationResponse { Reservation = ToProtoReservation(reservation), Success = true };
    }

    public override async Task<GetReservationsResponse> GetUserReservations(GetUserReservationsRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            return new GetReservationsResponse();
        }

        System.Collections.Generic.IReadOnlyList<AppModels.ReservationDto> reservations = await _reservationService.GetUserReservationsAsync(userId, context.CancellationToken);
        GetReservationsResponse response = new GetReservationsResponse();
        foreach (AppModels.ReservationDto reservation in reservations)
        {
            response.Reservations.Add(ToProtoReservation(reservation));
        }

        return response;
    }

    public override async Task<GetReservationsResponse> GetActiveReservations(GetActiveReservationsRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.ReservationDto> reservations = await _reservationService.GetActiveReservationsAsync(context.CancellationToken);
        GetReservationsResponse response = new GetReservationsResponse();
        foreach (AppModels.ReservationDto reservation in reservations)
        {
            response.Reservations.Add(ToProtoReservation(reservation));
        }

        return response;
    }

    public override async Task<ReservationResponse> GetActiveReservationForItem(GetActiveReservationForItemRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.ItemId, out Guid itemId))
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Invalid item ID format" };
        }

        AppModels.ReservationDto? reservation = await _reservationService.GetActiveReservationForItemAsync(
            FromProtoItemType(request.ItemType),
            itemId,
            context.CancellationToken);

        if (reservation is null)
        {
            return new ReservationResponse { Success = false, ErrorMessage = "No active reservation found" };
        }

        return new ReservationResponse { Reservation = ToProtoReservation(reservation), Success = true };
    }

    public override async Task<CompleteReservationResponse> CompleteReservation(CompleteReservationRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new CompleteReservationResponse { Success = false, ErrorMessage = "Invalid reservation ID format" };
        }

        AppModels.CompleteReservationResult result = await _reservationService.CompleteReservationAsync(id, context.CancellationToken);
        if (!result.Success)
        {
            return new CompleteReservationResponse { Success = false, ErrorMessage = result.ErrorMessage };
        }

        return new CompleteReservationResponse
        {
            Reservation = ToProtoReservation(result.Reservation!),
            Success = true,
            TotalCost = result.TotalCost?.ToString(CultureInfo.InvariantCulture),
        };
    }

    public override async Task<ReservationResponse> CancelReservation(CancelReservationRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new ReservationResponse { Success = false, ErrorMessage = "Invalid reservation ID format" };
        }

        AppModels.ReservationResult result = await _reservationService.CancelReservationAsync(id, context.CancellationToken);
        if (!result.Success)
        {
            return new ReservationResponse { Success = false, ErrorMessage = result.ErrorMessage };
        }

        return new ReservationResponse { Reservation = ToProtoReservation(result.Reservation!), Success = true };
    }

    public override async Task<CheckItemAvailabilityResponse> CheckItemAvailability(CheckItemAvailabilityRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.ItemId, out Guid itemId))
        {
            return new CheckItemAvailabilityResponse { Available = false };
        }

        bool available = await _reservationService.IsItemAvailableAsync(
            FromProtoItemType(request.ItemType),
            itemId,
            context.CancellationToken);

        return new CheckItemAvailabilityResponse { Available = available };
    }

    private static Space ToProtoSpace(AppModels.SpaceDto dto)
    {
        return new Space
        {
            Id = dto.Id.ToString(),
            Name = dto.Name,
            Type = ToProtoSpaceType(dto.Type),
            HourlyRate = dto.HourlyRate.ToString(CultureInfo.InvariantCulture),
            Status = ToProtoSpaceStatus(dto.Status),
        };
    }

    private static Hookah ToProtoHookah(AppModels.HookahDto dto)
    {
        return new Hookah
        {
            Id = dto.Id.ToString(),
            Name = dto.Name,
            Price = dto.Price.ToString(CultureInfo.InvariantCulture),
            Type = ToProtoHookahType(dto.Type),
            StockQuantity = dto.StockQuantity,
            HourlyRate = dto.HourlyRate.ToString(CultureInfo.InvariantCulture),
            Status = ToProtoHookahStatus(dto.Status),
        };
    }

    private static Reservation ToProtoReservation(AppModels.ReservationDto dto)
    {
        Reservation reservation = new Reservation
        {
            Id = dto.Id.ToString(),
            UserId = dto.UserId.ToString(),
            ItemType = ToProtoItemType(dto.ItemType),
            ItemId = dto.ItemId.ToString(),
            StartTime = dto.StartTime.ToString("O", CultureInfo.InvariantCulture),
            Status = ToProtoReservationStatus(dto.Status),
        };

        if (dto.EndTime.HasValue)
        {
            reservation.EndTime = dto.EndTime.Value.ToString("O", CultureInfo.InvariantCulture);
        }

        if (dto.OrderId.HasValue)
        {
            reservation.OrderId = dto.OrderId.Value.ToString();
        }

        return reservation;
    }

    private static SpaceType ToProtoSpaceType(Domain.Enums.SpaceType type)
    {
        return type switch
        {
            Domain.Enums.SpaceType.General => SpaceType.General,
            Domain.Enums.SpaceType.Vip => SpaceType.Vip,
            _ => SpaceType.Unspecified,
        };
    }

    private static Domain.Enums.SpaceType FromProtoSpaceType(SpaceType type)
    {
        return type switch
        {
            SpaceType.General => Domain.Enums.SpaceType.General,
            SpaceType.Vip => Domain.Enums.SpaceType.Vip,
            _ => Domain.Enums.SpaceType.General,
        };
    }

    private static SpaceStatus ToProtoSpaceStatus(Domain.Enums.SpaceStatus status)
    {
        return status switch
        {
            Domain.Enums.SpaceStatus.Available => SpaceStatus.Available,
            Domain.Enums.SpaceStatus.Occupied => SpaceStatus.Occupied,
            Domain.Enums.SpaceStatus.RequiresCleaning => SpaceStatus.RequiresCleaning,
            _ => SpaceStatus.Unspecified,
        };
    }

    private static Domain.Enums.SpaceStatus FromProtoSpaceStatus(SpaceStatus status)
    {
        return status switch
        {
            SpaceStatus.Available => Domain.Enums.SpaceStatus.Available,
            SpaceStatus.Occupied => Domain.Enums.SpaceStatus.Occupied,
            SpaceStatus.RequiresCleaning => Domain.Enums.SpaceStatus.RequiresCleaning,
            _ => Domain.Enums.SpaceStatus.Available,
        };
    }

    private static HookahType ToProtoHookahType(Domain.Enums.HookahType type)
    {
        return type switch
        {
            Domain.Enums.HookahType.Standard => HookahType.Standard,
            Domain.Enums.HookahType.Premium => HookahType.Premium,
            Domain.Enums.HookahType.Luxury => HookahType.Luxury,
            _ => HookahType.Unspecified,
        };
    }

    private static Domain.Enums.HookahType FromProtoHookahType(HookahType type)
    {
        return type switch
        {
            HookahType.Standard => Domain.Enums.HookahType.Standard,
            HookahType.Premium => Domain.Enums.HookahType.Premium,
            HookahType.Luxury => Domain.Enums.HookahType.Luxury,
            _ => Domain.Enums.HookahType.Standard,
        };
    }

    private static HookahStatus ToProtoHookahStatus(Domain.Enums.HookahStatus status)
    {
        return status switch
        {
            Domain.Enums.HookahStatus.Available => HookahStatus.Available,
            Domain.Enums.HookahStatus.RequiresCleaning => HookahStatus.RequiresCleaning,
            Domain.Enums.HookahStatus.Occupied => HookahStatus.Occupied,
            _ => HookahStatus.Unspecified,
        };
    }

    private static Domain.Enums.HookahStatus FromProtoHookahStatus(HookahStatus status)
    {
        return status switch
        {
            HookahStatus.Available => Domain.Enums.HookahStatus.Available,
            HookahStatus.RequiresCleaning => Domain.Enums.HookahStatus.RequiresCleaning,
            HookahStatus.Occupied => Domain.Enums.HookahStatus.Occupied,
            _ => Domain.Enums.HookahStatus.Available,
        };
    }

    private static ReservableItemType ToProtoItemType(Domain.Enums.ReservableItemType type)
    {
        return type switch
        {
            Domain.Enums.ReservableItemType.Space => ReservableItemType.Space,
            Domain.Enums.ReservableItemType.Hookah => ReservableItemType.Hookah,
            _ => ReservableItemType.Unspecified,
        };
    }

    private static Domain.Enums.ReservableItemType FromProtoItemType(ReservableItemType type)
    {
        return type switch
        {
            ReservableItemType.Space => Domain.Enums.ReservableItemType.Space,
            ReservableItemType.Hookah => Domain.Enums.ReservableItemType.Hookah,
            _ => Domain.Enums.ReservableItemType.Space,
        };
    }

    private static ReservationStatus ToProtoReservationStatus(Domain.Enums.ReservationStatus status)
    {
        return status switch
        {
            Domain.Enums.ReservationStatus.Active => ReservationStatus.Active,
            Domain.Enums.ReservationStatus.Completed => ReservationStatus.Completed,
            Domain.Enums.ReservationStatus.Cancelled => ReservationStatus.Cancelled,
            _ => ReservationStatus.Unspecified,
        };
    }
}
