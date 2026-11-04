using LabApi.Events.Attributes;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins.Enums;
using NorthwoodLib.Pools;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace LabApi.Events;

/// <summary>
/// LabApi Event class handling for Priority and extra logic.
/// </summary>
public class LabEvent
{
    /// <summary>
    /// Subscribe <paramref name="handler"/> into <paramref name="labEvent"/>.
    /// </summary>
    /// <param name="labEvent">The event to subscribe to.</param>
    /// <param name="handler">The handler to add.</param>
    /// <returns>The passed <paramref name="labEvent"/>.</returns>
    public static LabEvent operator +(LabEvent labEvent, LabEventHandler handler)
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
    public static LabEvent operator -(LabEvent labEvent, LabEventHandler handler)
    {
        labEvent.Remove(handler);
        return labEvent;
    }

    /// <summary>
    /// Gets the <see cref="LoadPriority"/> from the <paramref name="handler"/> if exists.
    /// </summary>
    /// <param name="handler">The handler to get the priority.</param>
    /// <returns>The <see cref="LoadPriority"/> the <paramref name="handler"/> has or <see cref="LoadPriority.Medium"/>.</returns>
    public static LoadPriority GetPriority(Delegate handler)
    {
        return handler.Method.GetCustomAttribute<EventPriorityAttribute>()?.Priority ?? LoadPriority.Medium;
    }

    /// <summary>
    /// Formats an error message for a <see cref="LabEventHandler"/>.
    /// </summary>
    /// <param name="eventHandler">The <see cref="LabEventHandler"/> that caused the error.</param>
    /// <param name="exception">The <see cref="Exception"/> that occurred.</param>
    /// <returns>The formatted error message.</returns>
    public static string FormatErrorMessage(Delegate eventHandler, Exception exception)
    {
        if (eventHandler.Target == null) // Static methods
        {
            return $"'{exception.GetType().Name}' occurred while invoking '{eventHandler.Method.Name}' on '{eventHandler.Method.DeclaringType}': '{exception.Message}', stack trace:\n{exception.StackTrace}";
        }

        return $"'{exception.GetType().Name}' occurred while invoking '{eventHandler.Method.Name}' on '{eventHandler.Target.GetType().FullName}': '{exception.Message}', stack trace:\n{exception.StackTrace}";
    }

    /// <summary>
    /// Stores a delegate list for this event with the correct priority.
    /// </summary>
    internal SortedDictionary<LoadPriority, List<Delegate>> SortedHandlers { get; } = [];

    /// <summary>
    /// Invoke this event.
    /// </summary>
    public void Invoke()
    {
        List<Delegate> handlers = ListPool<Delegate>.Shared.Rent();

        GetSortedHandlers(handlers);

        foreach (Delegate del in handlers)
        {
            try
            {
                // We invoke the subscriber as a lab event handler.
                if (del is LabEventHandler handler)
                {
                    handler.Invoke();
                }
            }
            catch (Exception e)
            {
                Logger.Error(FormatErrorMessage(del, e));
            }
        }

        ListPool<Delegate>.Shared.Return(handlers);
    }

    /// <summary>
    /// Add <paramref name="handler"/> into <see cref="SortedHandlers"/>.
    /// </summary>
    /// <param name="handler">The handler to add/subscribe.</param>
    /// <param name="priority">The priority this event has.</param>
    internal void Add(Delegate handler, LoadPriority priority = LoadPriority.Medium)
    {
        // If the handle doesn't have this priority create a new one.
        if (!SortedHandlers.TryGetValue(priority, out List<Delegate>? handlers))
        {
            handlers = SortedHandlers[priority] = [];
        }

        handlers.Add(handler);
    }

    /// <summary>
    /// Remove the <paramref name="handler"/> from internal invocation list.
    /// </summary>
    /// <param name="handler">The handler to remove/unsubscribe.</param>
    internal void Remove(Delegate handler)
    {
        // Get the priority by the event and remove it.
        LoadPriority priority = GetPriority(handler);
        SortedHandlers[priority].Remove(handler);
    }

    /// <summary>
    /// Flattens all handlers into a single <see cref="List{T}"/>.
    /// </summary>
    /// <param name="list">The list to sort handlers into.</param>
    protected void GetSortedHandlers(List<Delegate> list)
    {
        foreach ((_, List<Delegate>? original) in SortedHandlers)
        {
            foreach (Delegate del in original)
            {
                list.Add(del);
            }
        }
    }
}
