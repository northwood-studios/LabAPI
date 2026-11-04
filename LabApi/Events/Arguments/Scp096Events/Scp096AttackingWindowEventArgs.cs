using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using MapGeneration.Spawnables;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackingWindow"/> event.
/// </summary>
public class Scp096AttackingWindowEventArgs : EventArgs, IPlayerEvent, IWindowEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackingWindowEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="glass">The glass that is being attacked.</param>
    /// <param name="attackType">The type of attack being performed.</param>
    public Scp096AttackingWindowEventArgs(ReferenceHub hub, BreakableGlass glass, AttackType attackType)
    {
        Player = Player.Get(hub);
        Window = Window.Get(glass);
        AttackType = attackType;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the window that is being attacked.
    /// </summary>
    public Window Window { get; }

    /// <summary>
    /// Gets the type of attack being performed.
    /// </summary>
    public AttackType AttackType { get; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}