using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using PlayerStatsSystem;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;
using BaseBreakableDoor = Interactables.Interobjects.BreakableDoor;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackingDoor"/> event.
/// </summary>
/// <remarks>The event cannot be canceled if <see cref="AttackType"/> is <see cref="Scp096DamageHandler.AttackType.Charge"/>.</remarks>
public class Scp096AttackingDoorEventArgs : EventArgs, IPlayerEvent, IBreakableDoorEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackingDoorEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="door">The door that is being attacked.</param>
    /// <param name="attackType">The type of attack being performed.</param>
    public Scp096AttackingDoorEventArgs(ReferenceHub hub, BaseBreakableDoor door, AttackType attackType)
    {
        Player = Player.Get(hub);
        Door = BreakableDoor.Get(door);
        AttackType = attackType;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the door that is being attacked.
    /// </summary>
    public BreakableDoor Door { get; }

    /// <summary>
    /// Gets the type of attack being performed.
    /// </summary>
    /// <remarks>The event cannot be canceled if the type of attack is <see cref="Scp096DamageHandler.AttackType.Charge"/>.</remarks>
    public AttackType AttackType { get; }

    /// <inheritdoc />
    /// <remarks>The event cannot be canceled if <see cref="AttackType"/> is <see cref="Scp096DamageHandler.AttackType.Charge"/>.</remarks>
    public bool IsAllowed { get; set; }
}