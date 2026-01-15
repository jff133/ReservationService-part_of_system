using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ReservationService.Application.Abstractions;
using ReservationService.Application.Models;
using ReservationService.Domain.Entities;
using ReservationService.Domain.Enums;
using ReservationService.Domain.Events;
using ReservationService.Domain.Repositories;

namespace ReservationService.Application.Services;

public class ReservationServiceImpl : IReservationService
{
    private const string TaskCreateTopic = "TaskCreateTopic";
    private const string ReservableItemStateChangedTopic = "ReservableItemStateChangedEvent";

    private readonly IReservationRepository _reservationRepository;
    private readonly ISpaceRepository _spaceRepository;
    private readonly IHookahRepository _hookahRepository;
    private readonly IEventPublisher _eventPublisher;

    public ReservationServiceImpl(
        IReservationRepository reservationRepository,
        ISpaceRepository spaceRepository,
        IHookahRepository hookahRepository,
        IEventPublisher eventPublisher)
    {
        _reservationRepository = reservationRepository;
        _spaceRepository = spaceRepository;
        _hookahRepository = hookahRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<ReservationResult> CreateReservationAsync(CreateReservationRequest request, CancellationToken cancellationToken)
    {
        Reservation? existing = await _reservationRepository.GetActiveByItemAsync(request.ItemType, request.ItemId, cancellationToken);
        if (existing is not null)
        {
            return new ReservationResult(true, null, ToDto(existing));
        }

        bool isAvailable = await IsItemAvailableInternalAsync(request.ItemType, request.ItemId, cancellationToken);
        if (!isAvailable)
        {
            return new ReservationResult(false, "Item is not available for reservation", null);
        }

        var reservation = new Reservation(
            Guid.NewGuid(),
            request.UserId,
            request.ItemType,
            request.ItemId,
            DateTime.UtcNow,
            request.OrderId);

        await _reservationRepository.AddAsync(reservation, cancellationToken);

        await SetItemOccupiedAsync(request.ItemType, request.ItemId, cancellationToken);

        await CreatePrepareTaskAsync(request.ItemType, request.ItemId, cancellationToken);

        return new ReservationResult(true, null, ToDto(reservation));
    }

    public async Task<ReservationDto?> GetReservationByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Reservation? reservation = await _reservationRepository.GetByIdAsync(id, cancellationToken);
        return reservation is null ? null : ToDto(reservation);
    }

    public async Task<IReadOnlyList<ReservationDto>> GetUserReservationsAsync(Guid userId, CancellationToken cancellationToken)
    {
        IReadOnlyList<Reservation> reservations = await _reservationRepository.GetByUserIdAsync(userId, cancellationToken);
        return reservations.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<ReservationDto>> GetActiveReservationsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Reservation> reservations = await _reservationRepository.GetActiveReservationsAsync(cancellationToken);
        return reservations.Select(ToDto).ToList();
    }

    public async Task<ReservationDto?> GetActiveReservationForItemAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        Reservation? reservation = await _reservationRepository.GetActiveByItemAsync(itemType, itemId, cancellationToken);
        return reservation is null ? null : ToDto(reservation);
    }

    public async Task<CompleteReservationResult> CompleteReservationAsync(Guid id, CancellationToken cancellationToken)
    {
        Reservation? reservation = await _reservationRepository.GetByIdAsync(id, cancellationToken);
        if (reservation is null)
        {
            return new CompleteReservationResult(false, "Reservation not found", null, null);
        }

        if (reservation.Status != ReservationStatus.Active)
        {
            return new CompleteReservationResult(false, "Reservation is not active", null, null);
        }

        DateTime endTime = DateTime.UtcNow;
        reservation.Complete(endTime);
        await _reservationRepository.UpdateAsync(reservation, cancellationToken);

        decimal hourlyRate = await GetItemHourlyRateAsync(reservation.ItemType, reservation.ItemId, cancellationToken);
        decimal totalCost = reservation.CalculateCost(hourlyRate);

        await SetItemRequiresCleaningAsync(reservation.ItemType, reservation.ItemId, cancellationToken);

        await CreateCleanupTaskAsync(reservation.ItemType, reservation.ItemId, cancellationToken);

        return new CompleteReservationResult(true, null, ToDto(reservation), totalCost);
    }

    public async Task<ReservationResult> CancelReservationAsync(Guid id, CancellationToken cancellationToken)
    {
        Reservation? reservation = await _reservationRepository.GetByIdAsync(id, cancellationToken);
        if (reservation is null)
        {
            return new ReservationResult(false, "Reservation not found", null);
        }

        if (reservation.Status != ReservationStatus.Active)
        {
            return new ReservationResult(false, "Reservation is not active", null);
        }

        reservation.Cancel();
        await _reservationRepository.UpdateAsync(reservation, cancellationToken);

        await SetItemAvailableAsync(reservation.ItemType, reservation.ItemId, cancellationToken);

        return new ReservationResult(true, null, ToDto(reservation));
    }

    public async Task<bool> IsItemAvailableAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        bool hasActiveReservation = await _reservationRepository.HasActiveReservationAsync(itemType, itemId, cancellationToken);
        if (hasActiveReservation)
        {
            return false;
        }

        return await IsItemAvailableInternalAsync(itemType, itemId, cancellationToken);
    }

    private async Task<bool> IsItemAvailableInternalAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            return space?.IsAvailable() ?? false;
        }

        Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
        return hookah?.IsAvailable() ?? false;
    }

    private async Task<decimal> GetItemHourlyRateAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            return space?.HourlyRate ?? 0;
        }

        Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
        return hookah?.HourlyRate ?? 0;
    }

    private async Task<string> GetItemNameAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            return space?.Name ?? "Unknown Space";
        }

        Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
        return hookah?.Name ?? "Unknown Hookah";
    }

    private async Task SetItemOccupiedAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            if (space is not null)
            {
                string oldStatus = space.Status.ToString();
                space.SetStatus(SpaceStatus.Occupied);
                await _spaceRepository.UpdateAsync(space, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, space.Name, oldStatus, SpaceStatus.Occupied.ToString(), cancellationToken);
            }
        }
        else
        {
            Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
            if (hookah is not null)
            {
                string oldStatus = hookah.Status.ToString();
                hookah.SetStatus(HookahStatus.Occupied);
                await _hookahRepository.UpdateAsync(hookah, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, hookah.Name, oldStatus, HookahStatus.Occupied.ToString(), cancellationToken);
            }
        }
    }

    private async Task SetItemRequiresCleaningAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            if (space is not null)
            {
                string oldStatus = space.Status.ToString();
                space.SetStatus(SpaceStatus.RequiresCleaning);
                await _spaceRepository.UpdateAsync(space, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, space.Name, oldStatus, SpaceStatus.RequiresCleaning.ToString(), cancellationToken);
            }
        }
        else
        {
            Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
            if (hookah is not null)
            {
                string oldStatus = hookah.Status.ToString();
                hookah.SetStatus(HookahStatus.RequiresCleaning);
                await _hookahRepository.UpdateAsync(hookah, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, hookah.Name, oldStatus, HookahStatus.RequiresCleaning.ToString(), cancellationToken);
            }
        }
    }

    private async Task SetItemAvailableAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        if (itemType == ReservableItemType.Space)
        {
            Space? space = await _spaceRepository.GetByIdAsync(itemId, cancellationToken);
            if (space is not null)
            {
                string oldStatus = space.Status.ToString();
                space.SetStatus(SpaceStatus.Available);
                await _spaceRepository.UpdateAsync(space, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, space.Name, oldStatus, SpaceStatus.Available.ToString(), cancellationToken);
            }
        }
        else
        {
            Hookah? hookah = await _hookahRepository.GetByIdAsync(itemId, cancellationToken);
            if (hookah is not null)
            {
                string oldStatus = hookah.Status.ToString();
                hookah.SetStatus(HookahStatus.Available);
                await _hookahRepository.UpdateAsync(hookah, cancellationToken);
                await PublishItemStateChangedAsync(itemType, itemId, hookah.Name, oldStatus, HookahStatus.Available.ToString(), cancellationToken);
            }
        }
    }

    private async Task CreatePrepareTaskAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        string itemName = await GetItemNameAsync(itemType, itemId, cancellationToken);
        string taskType = itemType == ReservableItemType.Space ? "PrepareSpace" : "PrepareHookah";
        string assignedRole = itemType == ReservableItemType.Space ? "Cleaning" : "HookahMaster";

        var taskEvent = new TaskCreateEvent(
            $"Prepare {itemName}",
            $"Prepare {itemType} '{itemName}' for the guest",
            taskType,
            DateTime.UtcNow.AddMinutes(15),
            assignedRole,
            System.Text.Json.JsonSerializer.Serialize(new { ItemType = itemType.ToString(), ItemId = itemId, ItemName = itemName }),
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(TaskCreateTopic, taskEvent, cancellationToken);
    }

    private async Task CreateCleanupTaskAsync(ReservableItemType itemType, Guid itemId, CancellationToken cancellationToken)
    {
        string itemName = await GetItemNameAsync(itemType, itemId, cancellationToken);
        string taskType = itemType == ReservableItemType.Space ? "CleanSpace" : "CleanHookah";
        string assignedRole = itemType == ReservableItemType.Space ? "Cleaning" : "HookahMaster";

        var taskEvent = new TaskCreateEvent(
            $"Clean {itemName}",
            $"Clean {itemType} '{itemName}' after the guest",
            taskType,
            DateTime.UtcNow.AddMinutes(30),
            assignedRole,
            System.Text.Json.JsonSerializer.Serialize(new { ItemType = itemType.ToString(), ItemId = itemId, ItemName = itemName }),
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(TaskCreateTopic, taskEvent, cancellationToken);
    }

    private async Task PublishItemStateChangedAsync(
        ReservableItemType itemType,
        Guid itemId,
        string itemName,
        string oldStatus,
        string newStatus,
        CancellationToken cancellationToken)
    {
        var @event = new ReservableItemStateChangedEvent(
            itemType,
            itemId,
            itemName,
            oldStatus,
            newStatus,
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(ReservableItemStateChangedTopic, @event, cancellationToken);
    }

    private static ReservationDto ToDto(Reservation reservation)
    {
        return new ReservationDto(
            reservation.Id,
            reservation.UserId,
            reservation.ItemType,
            reservation.ItemId,
            reservation.StartTime,
            reservation.EndTime,
            reservation.OrderId,
            reservation.Status);
    }
}
