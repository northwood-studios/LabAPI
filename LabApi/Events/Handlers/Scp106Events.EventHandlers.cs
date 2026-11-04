using LabApi.Events.Arguments.Scp106Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-106.
/// </summary>
public static partial class Scp106Events
{
    /// <summary>
    /// Gets called when SCP-106 changes its stalk mode.
    /// </summary>
    public static LabEvent<Scp106ChangingStalkModeEventArgs> ChangingStalkMode = new();

    /// <summary>
    /// Gets called when SCP-106 has changed its stalk mode.
    /// </summary>
    public static LabEvent<Scp106ChangedStalkModeEventArgs> ChangedStalkMode = new();

    /// <summary>
    /// Gets called when SCP-106 is changing its vigor.
    /// </summary>
    public static LabEvent<Scp106ChangingVigorEventArgs> ChangingVigor = new();

    /// <summary>
    /// Gets called when SCP-106 has changed its vigor.
    /// </summary>
    public static LabEvent<Scp106ChangedVigorEventArgs> ChangedVigor = new();

    /// <summary>
    /// Gets called when SCP-106 uses the Hunter Atlas.
    /// </summary>
    public static LabEvent<Scp106UsedHunterAtlasEventArgs> UsedHunterAtlas = new();

    /// <summary>
    /// Gets called when SCP-106 is using the Hunter Atlas.
    /// </summary>
    public static LabEvent<Scp106UsingHunterAtlasEventArgs> UsingHunterAtlas = new();

    /// <summary>
    /// Gets called when SCP-106 is changing its submersion status.
    /// </summary>
    public static LabEvent<Scp106ChangingSubmersionStatusEventArgs> ChangingSubmersionStatus = new();

    /// <summary>
    /// Gets called when SCP-106 has changed its submersion status.
    /// </summary>
    public static LabEvent<Scp106ChangedSubmersionStatusEventArgs> ChangedSubmersionStatus = new();

    /// <summary>
    /// Gets called when SCP-106 is teleporting a player.
    /// </summary>
    public static LabEvent<Scp106TeleportingPlayerEvent> TeleportingPlayer = new();

    /// <summary>
    /// Gets called when SCP-106 has teleported a player.
    /// </summary>
    public static LabEvent<Scp106TeleportedPlayerEvent> TeleportedPlayer = new();

    /// <summary>
    /// Gets called when SCP-106 is attacking a player.
    /// </summary>
    public static LabEvent<Scp106AttackingEventArgs> Attacking = new();

    /// <summary>
    /// Gets called after SCP-106 has attacked a player.
    /// </summary>
    public static LabEvent<Scp106AttackedEventArgs> Attacked = new();
}
