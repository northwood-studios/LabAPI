using Cassie;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassiePlayedAnnouncement"/> event.
/// </summary>
public class CassiePlayedAnnouncementEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassiePlayedAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement that was started.</param>
    public CassiePlayedAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement that started playing.
    /// </summary>
    public CassieAnnouncement Announcement { get; }
}
