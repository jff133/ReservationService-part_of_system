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

public class SpaceServiceImpl : ISpaceService
{
    private const string ReservableItemStateChangedTopic = "ReservableItemStateChangedEvent";

    private readonly ISpaceRepository _spaceRepository;
    private readonly IEventPublisher _eventPublisher;

    public SpaceServiceImpl(ISpaceRepository spaceRepository, IEventPublisher eventPublisher)
    {
        _spaceRepository = spaceRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<SpaceDto> CreateSpaceAsync(CreateSpaceRequest request, CancellationToken cancellationToken)
    {
        bool exists = await _spaceRepository.ExistsAsync(request.Name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"Space with name '{request.Name}' already exists");
        }

        var space = new Space(Guid.NewGuid(), request.Name, request.Type, request.HourlyRate);
        await _spaceRepository.AddAsync(space, cancellationToken);

        return ToDto(space);
    }

    public async Task<SpaceDto?> GetSpaceByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Space? space = await _spaceRepository.GetByIdAsync(id, cancellationToken);
        return space is null ? null : ToDto(space);
    }

    public async Task<SpaceDto?> GetSpaceByNameAsync(string name, CancellationToken cancellationToken)
    {
        Space? space = await _spaceRepository.GetByNameAsync(name, cancellationToken);
        return space is null ? null : ToDto(space);
    }

    public async Task<IReadOnlyList<SpaceDto>> GetAllSpacesAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Space> spaces = await _spaceRepository.GetAllAsync(cancellationToken);
        return spaces.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<SpaceDto>> GetAvailableSpacesAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Space> spaces = await _spaceRepository.GetByStatusAsync(SpaceStatus.Available, cancellationToken);
        return spaces.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<SpaceDto>> GetSpacesByTypeAsync(SpaceType type, CancellationToken cancellationToken)
    {
        IReadOnlyList<Space> spaces = await _spaceRepository.GetByTypeAsync(type, cancellationToken);
        return spaces.Select(ToDto).ToList();
    }

    public async Task<SpaceDto?> UpdateSpaceStatusAsync(Guid id, SpaceStatus status, CancellationToken cancellationToken)
    {
        Space? space = await _spaceRepository.GetByIdAsync(id, cancellationToken);
        if (space is null)
        {
            return null;
        }

        SpaceStatus oldStatus = space.Status;
        space.SetStatus(status);
        await _spaceRepository.UpdateAsync(space, cancellationToken);

        await PublishStateChangedEventAsync(space, oldStatus.ToString(), status.ToString(), cancellationToken);

        return ToDto(space);
    }

    public async Task<bool> DeleteSpaceAsync(Guid id, CancellationToken cancellationToken)
    {
        Space? space = await _spaceRepository.GetByIdAsync(id, cancellationToken);
        if (space is null)
        {
            return false;
        }

        await _spaceRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static SpaceDto ToDto(Space space)
    {
        return new SpaceDto(space.Id, space.Name, space.Type, space.HourlyRate, space.Status);
    }

    private async Task PublishStateChangedEventAsync(
        Space space,
        string oldStatus,
        string newStatus,
        CancellationToken cancellationToken)
    {
        var @event = new ReservableItemStateChangedEvent(
            ReservableItemType.Space,
            space.Id,
            space.Name,
            oldStatus,
            newStatus,
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(ReservableItemStateChangedTopic, @event, cancellationToken);
    }
}
