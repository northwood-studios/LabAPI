using LabApi.Loader.Features.Plugins.Enums;
using System;

namespace LabApi.Events.Attributes;

/// <summary>
/// Represents an attribute that allows event handlers to be executed based on priority.
/// </summary>
/// <remarks>
/// Higher <see cref="Priority"/> handlers will run first.
/// </remarks>
[AttributeUsage(AttributeTargets.Method)]
public class EventPriorityAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EventPriorityAttribute"/> attribute.
    /// </summary>
    /// <param name="priority">The priority of the event.</param>
    public EventPriorityAttribute(LoadPriority priority = LoadPriority.Medium)
    {
        Priority = priority;
    }

    /// <summary>
    /// Gets the <see cref="LabEventHandler"/> priority.
    /// </summary>
    public LoadPriority Priority { get; }
}