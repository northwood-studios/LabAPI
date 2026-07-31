using Cassie;
using LabApi.Events.Arguments.Interfaces;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.CassieCancellingAnnouncement"/> event.
/// </summary>
public class CassieCancellingAnnouncementEventArgs : EventArgs, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CassieCancellingAnnouncementEventArgs"/> class.
    /// </summary>
    /// <param name="announcement">The announcement to be canceled.</param>
    public CassieCancellingAnnouncementEventArgs(CassieAnnouncement announcement)
    {
        IsAllowed = true;
        Announcement = announcement;
    }

    /// <summary>
    /// Gets the announcement to be canceled.
    /// </summary>
    public CassieAnnouncement Announcement { get; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
