using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using MapGeneration.Spawnables;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackedWindow"/> event.
/// </summary>
public class Scp096AttackedWindowEventArgs : EventArgs, IPlayerEvent, IWindowEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackedWindowEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="glass">The glass that was attacked.</param>
    /// <param name="attackType">The type of attack that was performed.</param>
    public Scp096AttackedWindowEventArgs(ReferenceHub hub, BreakableGlass glass, AttackType attackType)
    {
        Player = Player.Get(hub);
        Window = Window.Get(glass);
        AttackType = attackType;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the window that was attacked.
    /// </summary>
    public Window Window { get; }

    /// <summary>
    /// Gets the type of attack that was performed.
    /// </summary>
    public AttackType AttackType { get; }
}