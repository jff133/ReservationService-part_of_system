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

public class HookahServiceImpl : IHookahService
{
    private const string ReservableItemStateChangedTopic = "ReservableItemStateChangedEvent";

    private readonly IHookahRepository _hookahRepository;
    private readonly IEventPublisher _eventPublisher;

    public HookahServiceImpl(IHookahRepository hookahRepository, IEventPublisher eventPublisher)
    {
        _hookahRepository = hookahRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<HookahDto> CreateHookahAsync(CreateHookahRequest request, CancellationToken cancellationToken)
    {
        bool exists = await _hookahRepository.ExistsAsync(request.Name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"Hookah with name '{request.Name}' already exists");
        }

        var hookah = new Hookah(
            Guid.NewGuid(),
            request.Name,
            request.Price,
            request.Type,
            request.StockQuantity,
            request.HourlyRate);

        await _hookahRepository.AddAsync(hookah, cancellationToken);

        return ToDto(hookah);
    }

    public async Task<HookahDto?> GetHookahByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Hookah? hookah = await _hookahRepository.GetByIdAsync(id, cancellationToken);
        return hookah is null ? null : ToDto(hookah);
    }

    public async Task<HookahDto?> GetHookahByNameAsync(string name, CancellationToken cancellationToken)
    {
        Hookah? hookah = await _hookahRepository.GetByNameAsync(name, cancellationToken);
        return hookah is null ? null : ToDto(hookah);
    }

    public async Task<IReadOnlyList<HookahDto>> GetAllHookahsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Hookah> hookahs = await _hookahRepository.GetAllAsync(cancellationToken);
        return hookahs.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<HookahDto>> GetAvailableHookahsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Hookah> hookahs = await _hookahRepository.GetByStatusAsync(HookahStatus.Available, cancellationToken);
        return hookahs.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<HookahDto>> GetHookahsByTypeAsync(HookahType type, CancellationToken cancellationToken)
    {
        IReadOnlyList<Hookah> hookahs = await _hookahRepository.GetByTypeAsync(type, cancellationToken);
        return hookahs.Select(ToDto).ToList();
    }

    public async Task<HookahDto?> UpdateHookahStatusAsync(Guid id, HookahStatus status, CancellationToken cancellationToken)
    {
        Hookah? hookah = await _hookahRepository.GetByIdAsync(id, cancellationToken);
        if (hookah is null)
        {
            return null;
        }

        HookahStatus oldStatus = hookah.Status;
        hookah.SetStatus(status);
        await _hookahRepository.UpdateAsync(hookah, cancellationToken);

        await PublishStateChangedEventAsync(hookah, oldStatus.ToString(), status.ToString(), cancellationToken);

        return ToDto(hookah);
    }

    public async Task<bool> DeleteHookahAsync(Guid id, CancellationToken cancellationToken)
    {
        Hookah? hookah = await _hookahRepository.GetByIdAsync(id, cancellationToken);
        if (hookah is null)
        {
            return false;
        }

        await _hookahRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static HookahDto ToDto(Hookah hookah)
    {
        return new HookahDto(
            hookah.Id,
            hookah.Name,
            hookah.Price,
            hookah.Type,
            hookah.StockQuantity,
            hookah.HourlyRate,
            hookah.Status);
    }

    private async Task PublishStateChangedEventAsync(
        Hookah hookah,
        string oldStatus,
        string newStatus,
        CancellationToken cancellationToken)
    {
        var @event = new ReservableItemStateChangedEvent(
            ReservableItemType.Hookah,
            hookah.Id,
            hookah.Name,
            oldStatus,
            newStatus,
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(ReservableItemStateChangedTopic, @event, cancellationToken);
    }
}
