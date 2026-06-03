using Interactables.Interobjects.DoorUtils;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.PlayerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.PlayerEvents.DoorDamaging"/> event.
/// </summary>
public class PlayerDoorDamagingEventArgs : EventArgs, ICancellableEvent, IDoorEvent, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerDoorDamagingEventArgs"/> class.
    /// </summary>
    /// <param name="door">The door that is damaging.</param>
    /// <param name="hp">The damage to apply this door.</param>
    /// <param name="type">The type of damage this door received.</param>
    /// <param name="hub">The player who damaged the door.</param>
    public PlayerDoorDamagingEventArgs(DoorVariant door, float hp, DoorDamageType type, ReferenceHub hub)
    {
        Door = Door.Get(door);
        Damage = hp;
        DamageType = type;
        Player = Player.Get(hub);

        IsAllowed = true;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The player can be null when the attacker is default.
    /// </remarks>
    public Player? Player { get; }

    /// <summary>
    /// Gets the current Door.
    /// </summary>
    public Door Door { get; }

    /// <summary>
    /// Gets or sets the damage value.
    /// </summary>
    public float Damage { get; set; }

    /// <summary>
    /// Gets or sets the damage type.
    /// </summary>
    public DoorDamageType DamageType { get; set; }

    /// <inheritdoc/>
    public bool IsAllowed { get; set; }
}
