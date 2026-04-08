using LabApi.Features.Wrappers;

namespace LabApi.Events.Arguments.Interfaces;

/// <summary>
/// Represents an event that is related to an attacker player.
/// </summary>
public interface IAttackerPlayerEvent
{
    /// <summary>
    /// Gets the player that attacked the <see cref="IPlayerEvent.Player"/>.
    /// </summary>
    public Player? Attacker { get; }
}
