using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.BlackingOutRoom"/> event.
/// </summary>
public class Scp079BlackingOutRoomEventArgs : EventArgs, IPlayerEvent, IRoomEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079BlackingOutRoomEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="lightController">The affected light controller.</param>
    public Scp079BlackingOutRoomEventArgs(ReferenceHub hub, RoomLightController lightController)
    {
        Player = Player.Get(hub);
        LightsController = LightsController.Get(lightController);
        IsAllowed = true;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The affected light controller.
    /// </summary>
    public LightsController LightsController { get; set; }

    /// <summary>
    /// The affected room instance, based on the <see cref="LightsController"/>.
    /// </summary>
    public Room Room => LightsController.Room;

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
