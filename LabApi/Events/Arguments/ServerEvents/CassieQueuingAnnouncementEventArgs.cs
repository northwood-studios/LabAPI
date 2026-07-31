using Cassie;
using LabApi.Events.Arguments.Interfaces;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassieQueuingAnnouncement"/> event.
/// </summary>
public class CassieQueuingAnnouncementEventArgs : EventArgs, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassieQueuingAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement to be played.</param>
    public CassieQueuingAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        IsAllowed = true;
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement to be queued.
    /// </summary>
    /// <remarks>
    /// The <see cref="CassieAnnouncement.Payload"/> may be incomplete at the time of invocation.
    /// The payload may get glitchified right before the announcement begins playing.
    /// SCP termination announcements' payloads are only generated when the announcement starts playing.
    /// </remarks>
    public CassieAnnouncement Announcement { get; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
