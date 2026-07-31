using Cassie;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassieCancelledAnnouncement"/> event.
/// </summary>
public class CassieCancelledAnnouncementEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassieCancelledAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement that was canceled.</param>
    public CassieCancelledAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement that was canceled.
    /// </summary>
    public CassieAnnouncement Announcement { get; }
}
