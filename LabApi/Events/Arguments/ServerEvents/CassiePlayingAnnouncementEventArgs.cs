using Cassie;
using LabApi.Events.Arguments.Interfaces;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassiePlayingAnnouncement"/> event.
/// </summary>
public class CassiePlayingAnnouncementEventArgs : EventArgs, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassiePlayingAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement to be played.</param>
    public CassiePlayingAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        IsAllowed = true;
        Announcement = announcement;
    }

    /// <summary>
    /// Gets or sets the announcement to be played.
    /// </summary>
    /// <remarks>
    /// The <see cref="CassieAnnouncement.Payload"/> may be incomplete at the time of invocation.
    /// The payload may get glitchified right after the <see cref="Handlers.ServerEvents.CassiePlayingAnnouncement">PlayingAnnouncement</see> event.
    /// SCP termination announcements' payloads are generated right after the <see cref="Handlers.ServerEvents.CassiePlayingAnnouncement">PlayingAnnouncement</see> event.
    /// </remarks>
    public CassieAnnouncement Announcement { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
