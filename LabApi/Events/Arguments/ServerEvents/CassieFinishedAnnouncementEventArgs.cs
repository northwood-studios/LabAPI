using Cassie;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassieFinishedAnnouncement"/> event.
/// </summary>
public class CassieFinishedAnnouncementEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassieFinishedAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement that has completed playing.</param>
    public CassieFinishedAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement that has completed playing.
    /// </summary>
    public CassieAnnouncement Announcement { get; }
}
