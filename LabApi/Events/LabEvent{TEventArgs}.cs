using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins.Enums;
using NorthwoodLib.Pools;
using System;
using System.Collections.Generic;

namespace LabApi.Events;

/// <summary>
/// LabApi Event class handling for Priority and extra logic.
/// </summary>
/// <typeparam name="TEventArgs">The type of the <see cref="EventArgs"/> of the event.</typeparam>
public class LabEvent<TEventArgs> : LabEvent
    where TEventArgs : EventArgs
{
    /// <summary>
    /// Subscribe <paramref name="handler"/> into <paramref name="labEvent"/>.
    /// </summary>
    /// <param name="labEvent">The event to subscribe to.</param>
    /// <param name="handler">The handler to add.</param>
    /// <returns>The passed <paramref name="labEvent"/>.</returns>
    public static LabEvent<TEventArgs> operator +(LabEvent<TEventArgs> labEvent, LabEventHandler<TEventArgs> handler)
    {
        labEvent.Add(handler, GetPriority(handler));
        return labEvent;
    }

    /// <summary>
    /// Unsubscribe <paramref name="handler"/> from <paramref name="labEvent"/>.
    /// </summary>
    /// <param name="labEvent">The event to unsubscribe to.</param>
    /// <param name="handler">The handler to remove.</param>
    /// <returns>The passed <paramref name="labEvent"/>.</returns>
    public static LabEvent<TEventArgs> operator -(LabEvent<TEventArgs> labEvent, LabEventHandler<TEventArgs> handler)
    {
        labEvent.Remove(handler);
        return labEvent;
    }

    /// <summary>
    /// Add <paramref name="handler"/> into <see cref="LabEvent.SortedHandlers"/>.
    /// </summary>
    /// <param name="handler">The handler to add/subscribe.</param>
    /// <param name="priority">The priority this event has.</param>
    public void Add(LabEventHandler<TEventArgs> handler, LoadPriority priority = LoadPriority.Medium)
    {
        Add((Delegate)handler, priority);
    }

    /// <summary>
    /// Remove the <paramref name="handler"/> from internal invocation list.
    /// </summary>
    /// <param name="handler">The handler to remove/unsubscribe.</param>
    public void Remove(LabEventHandler<TEventArgs> handler)
    {
        Remove((Delegate)handler);
    }

    /// <summary>
    /// Invoke this event.
    /// </summary>
    /// <param name="args">The event arg instance.</param>
    public void Invoke(TEventArgs args)
    {
        List<Delegate> handlers = ListPool<Delegate>.Shared.Rent();

        GetSortedHandlers(handlers);

        foreach (Delegate del in handlers)
        {
            try
            {
                // We invoke the subscriber as a lab event handler.
                if (del is LabEventHandler<TEventArgs> handler)
                {
                    handler.Invoke(args);
                }
            }
            catch (Exception e)
            {
                Logger.Error(FormatErrorMessage(del, e));
            }
        }

        ListPool<Delegate>.Shared.Return(handlers);
    }
}
