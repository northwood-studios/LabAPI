using LabApi.Events.Arguments.Scp049Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-049.
/// </summary>
public static partial class Scp049Events
{
    /// <summary>
    /// Gets called when SCP-049 is starting a resurrection.
    /// </summary>
    public static LabEvent<Scp049StartingResurrectionEventArgs> StartingResurrection = new();

    /// <summary>
    /// Gets called when SCP-049 has finished resurrecting and is about to resurrect a body.
    /// </summary>
    public static LabEvent<Scp049ResurrectingBodyEventArgs> ResurrectingBody = new();

    /// <summary>
    /// Gets called when SCP-049 has resurrected a body.
    /// </summary>
    public static LabEvent<Scp049ResurrectedBodyEventArgs> ResurrectedBody = new();

    /// <summary>
    /// Gets called when SCP-049 is using its doctors call ability.
    /// </summary>
    public static LabEvent<Scp049UsingDoctorsCallEventArgs> UsingDoctorsCall = new();

    /// <summary>
    /// Gets called when SCP-049 has used its doctors call ability.
    /// </summary>
    public static LabEvent<Scp049UsedDoctorsCallEventArgs> UsedDoctorsCall = new();

    /// <summary>
    /// Gets called when SCP-049 is using its sense ability.
    /// </summary>
    public static LabEvent<Scp049UsingSenseEventArgs> UsingSense = new();

    /// <summary>
    /// Gets called when SCP-049 has used its sense ability.
    /// </summary>
    public static LabEvent<Scp049UsedSenseEventArgs> UsedSense = new();

    /// <summary>
    /// Gets called when SCP-049 is using its attack ability.
    /// </summary>
    public static LabEvent<Scp049AttackingEventArgs> Attacking = new();

    /// <summary>
    /// Gets called when SCP-049 has used its attack ability.
    /// </summary>
    public static LabEvent<Scp049AttackedEventArgs> Attacked = new();

    /// <summary>
    /// Gets called when SCP-049 has lost a target.
    /// </summary>
    public static LabEvent<Scp049SenseLostTargetEventArgs> SenseLostTarget = new();

    /// <summary>
    /// Gets called when SCP-049 has killed a target.
    /// </summary>
    public static LabEvent<Scp049SenseKilledTargetEventArgs> SenseKilledTarget = new();
}