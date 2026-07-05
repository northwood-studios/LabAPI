using LabApi.Events.Arguments.Scp939Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to SCP-939.
/// </summary>
public static partial class Scp939Events
{
    /// <summary>
    /// Gets called when SCP-939 is attacking.
    /// </summary>
    public static LabEvent<Scp939AttackingEventArgs> Attacking = new();

    /// <summary>
    /// Gets called when SCP-939 has attacked.
    /// </summary>
    public static LabEvent<Scp939AttackedEventArgs> Attacked = new();

    /// <summary>
    /// Gets called when SCP-939 is creating an amnestic cloud.
    /// </summary>
    public static LabEvent<Scp939CreatingAmnesticCloudEventArgs> CreatingAmnesticCloud = new();

    /// <summary>
    /// Gets called when SCP-939 has created an amnestic cloud.
    /// </summary>
    public static LabEvent<Scp939CreatedAmnesticCloudEventArgs> CreatedAmnesticCloud = new();

    /// <summary>
    /// Gets called when SCP-939 is lunging.
    /// </summary>
    public static LabEvent<Scp939LungingEventArgs> Lunging = new();

    /// <summary>
    /// Gets called when SCP-939 has lunged.
    /// </summary>
    public static LabEvent<Scp939LungedEventArgs> Lunged = new();

    /// <summary>
    /// Gets called when SCP-939 has focused.
    /// </summary>
    public static LabEvent<Scp939FocusedEventArgs> Focused = new();

    /// <summary>
    /// Gets called when SCP-939 is mimicking the environment.
    /// </summary>
    public static LabEvent<Scp939MimickingEnvironmentEventArgs> MimickingEnvironment = new();

    /// <summary>
    /// Gets called when SCP-939 has mimicked the environment.
    /// </summary>
    public static LabEvent<Scp939MimickedEnvironmentEventArgs> MimickedEnvironment = new();

    /// <summary>
    /// Gets called when SCP-939 requesting to create an amnestic cloud.
    /// </summary>
    public static LabEvent<Scp939RequestAmnesticCloudEventArgs> RequestAmnesticCloud = new();
}