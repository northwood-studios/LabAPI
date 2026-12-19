using System;
using System.Collections.Generic;

namespace LabApi.Events.CustomHandlers;

/// <summary>
/// Handles custom logic for any event.
/// </summary>
public abstract partial class CustomEventsHandler
{
    /// <summary>
    /// Internal dictionary to store the registered events and their delegates.
    /// </summary>
    internal Dictionary<LabEvent, Delegate> InternalEvents { get; } = [];

    /// <summary>
    /// Gets called when an instance of this <see cref="CustomEventsHandler"/> is registered
    /// in <see cref="CustomHandlersManager.RegisterEventsHandler"/>.
    /// </summary>
    public virtual void OnEventHandlerRegistered()
    {
    }

    /// <summary>
    /// Gets called when an instance of this <see cref="CustomEventsHandler"/> is unregistered
    /// in <see cref="CustomHandlersManager.UnregisterEventsHandler"/>.
    /// </summary>
    public virtual void OnEventHandlerUnregistered()
    {
    }
}