using LabApi.Events.Arguments.ObjectiveEvents;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to objectives.
/// </summary>
public static partial class ObjectiveEvents
{
    /// <summary>
    /// Gets called when <b>any</b> objective is being completed.<br/>
    /// Use specific events or the subclasses of the <see cref="ObjectiveCompletingBaseEventArgs"/> to determine which kind of the objective is being completed.
    /// </summary>
    /// <remarks>
    /// This event is called <b>after</b> the very specific objective event has been triggered.
    /// </remarks>
    public static LabEvent<ObjectiveCompletingBaseEventArgs> Completing = new();

    /// <summary>
    /// Gets called when <b>any</b> objective has been completed.<br/>
    /// Use specific events or the subclasses of the <see cref="ObjectiveCompletedBaseEventArgs"/> to determine which kind of the objective has been completed.
    /// </summary>
    /// <remarks>
    /// This event is called <b>after</b> the very specific objective event has been triggered.
    /// </remarks>
    public static LabEvent<ObjectiveCompletedBaseEventArgs> Completed = new();

    /// <summary>
    /// Gets called when the enemy kill objective is being completed.
    /// </summary>
    public static LabEvent<EnemyKillingObjectiveEventArgs> KillingEnemyCompleting = new();

    /// <summary>
    /// Gets called when the enemy kill objective has been completed.
    /// </summary>
    public static LabEvent<EnemyKilledObjectiveEventArgs> KilledEnemyCompleted = new();

    /// <summary>
    /// Gets called when the player escape objective is being completed.
    /// </summary>
    public static LabEvent<EscapingObjectiveEventArgs> EscapingCompleting = new();

    /// <summary>
    /// Gets called when the player escape objective has been completed.
    /// </summary>
    public static LabEvent<EscapedObjectiveEventArgs> EscapedCompleted = new();

    /// <summary>
    /// Gets called when the generator activated objective is being completed.
    /// </summary>
    public static LabEvent<GeneratorActivatingObjectiveEventArgs> ActivatingGeneratorCompleting = new();

    /// <summary>
    /// Gets called when the generator activated objective has been completed.
    /// </summary>
    public static LabEvent<GeneratorActivatedObjectiveEventArgs> ActivatedGeneratorCompleted = new();

    /// <summary>
    /// Gets called when the scp damage objective is being completed.
    /// </summary>
    public static LabEvent<ScpDamagingObjectiveEventArgs> DamagingScpCompleting = new();

    /// <summary>
    /// Gets called when the scp damage objective has been completed.
    /// </summary>
    public static LabEvent<ScpDamagedObjectiveEventArgs> DamagedScpCompleted = new();

    /// <summary>
    /// Gets called when the scp item pickup objective is being completed.
    /// </summary>
    public static LabEvent<ScpItemPickingObjectiveEventArgs> PickingScpItemCompleting = new();

    /// <summary>
    /// Gets called when the scp item pickup objective has been completed.
    /// </summary>
    public static LabEvent<ScpItemPickedObjectiveEventArgs> PickedScpItemCompleted = new();
}
