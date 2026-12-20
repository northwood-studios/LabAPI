using LabApi.Loader.Features.Plugins.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace LabApi.Events.CustomHandlers;

/// <summary>
/// Handles the registration of custom event handlers.
/// </summary>
public static partial class CustomHandlersManager
{
    /// <summary>
    /// Registers all the events from the specified handler.
    /// </summary>
    /// <param name="handler">The handler to register.</param>
    /// <typeparam name="T">The type of the handler.</typeparam>
    public static void RegisterEventsHandler<T>(T handler)
        where T : CustomEventsHandler
    {
        Type handlerType = handler.GetType();
        RegisterEvents(handler, handlerType);
    }

    /// <summary>
    /// Unregisters all the events from the specified handler.
    /// </summary>
    /// <param name="handler">The handler to unregister.</param>
    /// <typeparam name="T">The type of the handler.</typeparam>
    public static void UnregisterEventsHandler<T>(T handler)
        where T : CustomEventsHandler
    {
        // We can simply iterate through the internal dictionary and remove the events.
        foreach (KeyValuePair<LabEvent, Delegate> pair in handler.InternalEvents)
        {
            LabEvent labEvent = pair.Key;
            Delegate del = pair.Value;

            labEvent.Remove(del);
        }

        // And we clear the internal dictionary.
        handler.InternalEvents.Clear();

        // And finally we call the custom unregister events
        handler.OnEventHandlerUnregistered();
    }

    /// <summary>
    /// Checks if the event is overriden and subscribes the handler to the event if it is.
    /// </summary>
    /// <param name="handler">The custom event handler instance.</param>
    /// <param name="handlerType">The <see cref="Type"/> of the handler instance.</param>
    /// <param name="methodDelegate">The <see langword="nameof"/> of the <see cref="CustomEventsHandler"/> event method.</param>
    /// <param name="eventType">The <see cref="Type"/> class of the handler.</param>
    /// <param name="eventName">The <see langword="nameof"/> the event in the handler.</param>
    /// <typeparam name="T">The custom event handler type.</typeparam>
    public static void CheckEvent<T>(T handler, Type handlerType, string methodDelegate, Type eventType, string eventName)
        where T : CustomEventsHandler
    {
        // We first get the method from the handler, there can be custom methods names as the original events but with different overloads, so we filter them.
        MethodInfo[] candidates = handlerType.GetMethods(BindingFlags.Public | BindingFlags.Instance);

        MethodInfo? method = null;
        foreach (MethodInfo candidate in candidates)
        {
            if (candidate.Name == methodDelegate && IsOverride(candidate))
            {
                method = candidate;
                break;
            }
        }

        if (method == null)
        {
            return;
        }

        // We get the field from the event type.
        FieldInfo fieldInfo = eventType.GetField(eventName);

        // We check if the field is a LabEvent, if not we quit.
        object? labEventObject = fieldInfo.GetValue(null);
        if (labEventObject is not LabEvent labEvent)
        {
            return;
        }

        // These are required for creating a delegate and the generic delegate too.
        Delegate del;
        Type[] genericArgument = fieldInfo.FieldType.GetGenericArguments();

        // Check if the generic argument is empty, that means it is a normal handler.
        if (genericArgument.Length == 0)
        {
            del = Delegate.CreateDelegate(typeof(LabEventHandler), handler, method);
        }
        else
        {
            // We get the generic and create a type for it.
            Type argType = genericArgument[0];
            Type eventHandlerType = typeof(LabEventHandler<>).MakeGenericType(argType);

            // Then we create a generic delegate.
            del = Delegate.CreateDelegate(eventHandlerType, handler, method);
        }

        // Get the priority then add the delegate.
        LoadPriority priority = LabEvent.GetPriority(del);
        labEvent.Add(del, priority);

        // We add the event and the delegate to the internal dictionary.
        handler.InternalEvents.Add(labEvent, del);
    }

    /// <summary>
    /// Whether the method is an override or the base definition.
    /// </summary>
    private static bool IsOverride(MethodInfo method)
    {
        // Based on the definition of the method, we check if the declaring type is different.
        return method.GetBaseDefinition().DeclaringType != method.DeclaringType;
    }

    static partial void RegisterEvents<T>(T handler, Type handlerType)
        where T : CustomEventsHandler;
}