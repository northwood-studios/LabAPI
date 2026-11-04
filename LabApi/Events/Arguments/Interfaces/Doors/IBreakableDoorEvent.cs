using LabApi.Features.Wrappers;

namespace LabApi.Events.Arguments.Interfaces;

/// <summary>
/// Represents an event that involves a breakable door.
/// </summary>
public interface IBreakableDoorEvent : IDoorEvent
{
    /// <inheritdoc />
    Door IDoorEvent.Door => Door;

    /// <summary>
    /// The breakable door that is involved in the event.
    /// </summary>
    public new BreakableDoor Door { get; }
}
