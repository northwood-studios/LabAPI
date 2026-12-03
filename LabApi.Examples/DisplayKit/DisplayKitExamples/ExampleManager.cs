using System;
using System.Collections.Generic;
using System.Linq;
using DisplayKitExamples.Commands;
using LabApi.Events.CustomHandlers;

namespace DisplayKitExamples;

/// <summary>
/// Manages the enabled state and implementation of DisplayKit examples.
/// </summary>
public static class ExampleManager
{

    private static readonly Dictionary<ExampleName, CustomEventsHandler> Examples = new();

    public static bool Enable(ExampleName name)
    {
        if (Examples.ContainsKey(name))
        {
            return false;
        }

        EnableInternal(name);
        return true;
    }

    public static bool Disable(ExampleName name)
    {
        if (!Examples.TryGetValue(name, out CustomEventsHandler? example))
        {
            return false;
        }

        DisableInternal(example);
        Examples.Remove(name);
        return true;
    }

    public static int ReloadActive()
    {
        foreach (KeyValuePair<ExampleName, CustomEventsHandler> kvp in Examples.ToArray())
        {
            DisableInternal(kvp.Value);
            EnableInternal(kvp.Key);
        }

        return Examples.Count;
    }

    private static CustomEventsHandler CreateExample(ExampleName name) => name switch
    {
        ExampleName.Welcome => Create<UI.Properties.WelcomeUI, UI.Extensions.WelcomeUI>(),
        ExampleName.Health => Create<UI.Properties.HealthUIManager, UI.Extensions.HealthUIManager>(),
        ExampleName.Announcement => Create<UI.Properties.AnnouncementUI, UI.Extensions.AnnouncementUI>(),
        ExampleName.Scoreboard => Create<UI.Properties.ScoreboardUI, UI.Extensions.ScoreboardUI>(),
        _ => throw new ArgumentOutOfRangeException()
    };

    private static CustomEventsHandler Create<TProperties, TExtensions>()
        where TProperties : CustomEventsHandler, new()
        where TExtensions : CustomEventsHandler, new()
        => ImplementationCommand.UseExtensions ? new TExtensions() : new TProperties();

    private static void EnableInternal(ExampleName name)
    {
        CustomEventsHandler example = Examples[name] = CreateExample(name);
        CustomHandlersManager.RegisterEventsHandler(example);
    }

    private static void DisableInternal(CustomEventsHandler example)
    {
        CustomHandlersManager.UnregisterEventsHandler(example);
        (example as IDisposable)?.Dispose();
    }

}
