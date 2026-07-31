using Cassie;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassieQueuedAnnouncement"/> event.
/// </summary>
public class CassieQueuedAnnouncementEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassieQueuedAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement that was queued.</param>
    public CassieQueuedAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement that was queued.
    /// </summary>
    public CassieAnnouncement Announcement { get; }
}
