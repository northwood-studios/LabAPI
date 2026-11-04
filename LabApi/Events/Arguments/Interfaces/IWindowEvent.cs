using LabApi.Features.Wrappers;

namespace LabApi.Events.Arguments.Interfaces;

/// <summary>
/// Represents an event that involves a breakable window.
/// </summary>
public interface IWindowEvent
{
    /// <summary>
    /// The breakable window that is involved in the event.
    /// </summary>
    Window Window { get; }
}
