using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;
using BaseBreakableDoor = Interactables.Interobjects.BreakableDoor;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackedDoor"/> event.
/// </summary>
public class Scp096AttackedDoorEventArgs : EventArgs, IPlayerEvent, IBreakableDoorEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackedDoorEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="door">The door that was attacked.</param>
    /// <param name="attackType">The type of attack that was performed.</param>
    public Scp096AttackedDoorEventArgs(ReferenceHub hub, BaseBreakableDoor door, AttackType attackType)
    {
        Player = Player.Get(hub);
        Door = BreakableDoor.Get(door);
        AttackType = attackType;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the door that was attacked.
    /// </summary>
    public BreakableDoor Door { get; }

    /// <summary>
    /// Gets the type of attack that was performed.
    /// </summary>
    public AttackType AttackType { get; }
}
