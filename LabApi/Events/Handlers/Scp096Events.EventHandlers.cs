using LabApi.Events.Arguments.Scp096Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-096.
/// </summary>
public static partial class Scp096Events
{
    /// <summary>
    /// Gets called when SCP-096 is getting a target added.
    /// </summary>
    public static LabEvent<Scp096AddingTargetEventArgs> AddingTarget = new();

    /// <summary>
    /// Gets called when SCP-096 has got a target added.
    /// </summary>
    public static LabEvent<Scp096AddedTargetEventArgs> AddedTarget = new();

    /// <summary>
    /// Gets called when SCP-096 is changing a state.
    /// </summary>
    public static LabEvent<Scp096ChangingStateEventArgs> ChangingState = new();

    /// <summary>
    /// Gets called when SCP-096 has changed a state.
    /// </summary>
    public static LabEvent<Scp096ChangedStateEventArgs> ChangedState = new();

    /// <summary>
    /// Gets called when SCP-096 is charging.
    /// </summary>
    public static LabEvent<Scp096ChargingEventArgs> Charging = new();

    /// <summary>
    /// Gets called when SCP-096 has charged.
    /// </summary>
    public static LabEvent<Scp096ChargedEventArgs> Charged = new();

    /// <summary>
    /// Gets called when SCP-096 is enraging.
    /// </summary>
    public static LabEvent<Scp096EnragingEventArgs> Enraging = new();

    /// <summary>
    /// Gets called when SCP-096 has enraged.
    /// </summary>
    public static LabEvent<Scp096EnragedEventArgs> Enraged = new();

    /// <summary>
    /// Gets called when SCP-096 is prying a gate.
    /// </summary>
    public static LabEvent<Scp096PryingGateEventArgs> PryingGate = new();

    /// <summary>
    /// Gets called when SCP-096 has pried a gate.
    /// </summary>
    public static LabEvent<Scp096PriedGateEventArgs> PriedGate = new();

    /// <summary>
    /// Gets called when SCP-096 starts crying.
    /// </summary>
    public static LabEvent<Scp096StartCryingEventArgs> StartCrying = new();

    /// <summary>
    /// Gets called when SCP-096 has started crying.
    /// </summary>
    public static LabEvent<Scp096StartedCryingEventArgs> StartedCrying = new();

    /// <summary>
    /// Gets called when SCP-096 is trying not to cry.
    /// </summary>
    public static LabEvent<Scp096TryingNotToCryEventArgs> TryingNotToCry = new();

    /// <summary>
    /// Gets called when SCP-096 has tried not to cry.
    /// </summary>
    public static LabEvent<Scp096TriedNotToCryEventArgs> TriedNotToCry = new();

    /// <summary>
    /// Gets called when SCP-096 is attacking a player.
    /// </summary>
    public static LabEvent<Scp096AttackingPlayerEventArgs> AttackingPlayer = new();

    /// <summary>
    /// Gets called after SCP-096 has attacked a player.
    /// </summary>
    public static LabEvent<Scp096AttackedPlayerEventArgs> AttackedPlayer = new();

    /// <summary>
    /// Gets called when SCP-096 is attacking a breakable door.
    /// </summary>
    /// <remarks>The event cannot be canceled if <see cref="Scp096AttackingDoorEventArgs.AttackType"/> is <see cref="PlayerStatsSystem.Scp096DamageHandler.AttackType.Charge"/>.</remarks>
    public static LabEvent<Scp096AttackingDoorEventArgs> AttackingDoor = new();

    /// <summary>
    /// Gets called after SCP-096 has attacked a breakable door.
    /// </summary>
    public static LabEvent<Scp096AttackedDoorEventArgs> AttackedDoor = new();

    /// <summary>
    /// Gets called when SCP-096 is attacking a breakable window.
    /// </summary>
    public static LabEvent<Scp096AttackingWindowEventArgs> AttackingWindow = new();

    /// <summary>
    /// Gets called after SCP-096 has attacking a breakable window.
    /// </summary>
    public static LabEvent<Scp096AttackingWindowEventArgs> AttackedWindow = new();
}
