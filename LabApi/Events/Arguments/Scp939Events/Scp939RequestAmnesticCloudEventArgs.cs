using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp939Events;

/// <summary>
/// Represents the event arguments for when SCP-939 requesting to create an amnestic cloud.
/// </summary>
public class Scp939RequestAmnesticCloudEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp939RequestAmnesticCloudEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-939 player instance.</param>
    /// <param name="targetState">The request target state.</param>
    public Scp939RequestAmnesticCloudEventArgs(ReferenceHub hub, bool targetState)
    {
        Player = Player.Get(hub);
        TargetState = targetState;
    }

    /// <summary>
    /// The SCP-939 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets or sets the requested target state.
    /// </summary>
    public bool TargetState { get; set; }
}