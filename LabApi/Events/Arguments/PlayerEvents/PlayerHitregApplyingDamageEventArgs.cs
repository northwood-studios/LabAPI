using InventorySystem.Items.Firearms.Modules;
using InventorySystem.Items.Firearms.Modules.Misc;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.PlayerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.PlayerEvents.HitregApplyingDamage"/> event.
/// </summary>
public class PlayerHitregApplyingDamageEventArgs : EventArgs, IPlayerEvent, IFirearmItemEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerHitregApplyingDamageEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The player who started the hitrag scan.</param>
    /// <param name="firearm">The firearm the hitscan runs on.</param>
    /// <param name="hitscanResult">The hitscan result before applying.</param>
    /// <param name="moduleBase">The hitreg module base for the <paramref name="firearm"/>.</param>
    public PlayerHitregApplyingDamageEventArgs(ReferenceHub hub, InventorySystem.Items.Firearms.Firearm firearm, HitscanResult hitscanResult, HitscanHitregModuleBase moduleBase)
    {
        Player = Player.Get(hub);
        FirearmItem = FirearmItem.Get(firearm);
        HitscanResult = hitscanResult;
        HitregModuleBase = moduleBase;

        IsAllowed = true;
    }

    /// <summary>
    /// Gets the player shot the <see cref="FirearmItem"/>.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the firearm that started hitreg scan.
    /// </summary>
    public FirearmItem FirearmItem { get; }

    /// <summary>
    /// Gets or sets the result of the hitscan operation.
    /// </summary>
    public HitscanResult HitscanResult { get; set; }

    /// <summary>
    /// Gets the module this scan runs on.
    /// </summary>
    public HitscanHitregModuleBase HitregModuleBase { get; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}