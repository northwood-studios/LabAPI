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
}