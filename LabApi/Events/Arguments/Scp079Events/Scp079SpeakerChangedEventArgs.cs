using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using PlayerRoles.PlayableScps.Scp079;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.SpeakerChanged"/> event.
/// </summary>
public class Scp079SpeakerChangedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079SpeakerChangedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="speaker">The new nearest speaker.</param>
    public Scp079SpeakerChangedEventArgs(ReferenceHub hub, Scp079Speaker speaker)
    {
        Speaker = speaker;
        Player = Player.Get(hub);
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The new nearest speaker.
    /// </summary>
    public Scp079Speaker Speaker { get; }
}
