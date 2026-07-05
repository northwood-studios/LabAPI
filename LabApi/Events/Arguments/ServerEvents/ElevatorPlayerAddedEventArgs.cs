using Interactables.Interobjects;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.ElevatorPlayerAdded"/> event.
/// </summary>
public class ElevatorPlayerAddedEventArgs : EventArgs, IPlayerEvent, IElevatorEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorPlayerAddedEventArgs"/> class.
    /// </summary>
    /// <param name="chamber">The elevator this player is added to.</param>
    /// <param name="hub">The player.</param>
    public ElevatorPlayerAddedEventArgs(ElevatorChamber chamber, ReferenceHub hub)
    {
        Elevator = Elevator.Get(chamber);
        Player = Player.Get(hub);
    }

    /// <inheritdoc />
    public Player Player { get; }

    /// <inheritdoc />
    public Elevator Elevator { get; }
}
