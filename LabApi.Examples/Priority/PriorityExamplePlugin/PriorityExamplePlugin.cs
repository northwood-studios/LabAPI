using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Attributes;
using LabApi.Events.CustomHandlers;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using System;

namespace PriorityExamplePlugin;

internal class PriorityExamplePlugin : Plugin
{
    public override string Name { get; } = "Priority";

    public override string Description { get; } = "Simple example plugin that demonstrates using of Event Priority.";

    public override string Author { get; } = "Northwood";

    public override Version Version { get; } = new Version(1, 0, 0, 0);

    public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);

    private readonly ExampleHandler handler = new();
    private readonly AnotherExampleHandler anotherExample = new();

    public override void Enable()
    {
        // You can subscribe with any way.
        ServerEvents.WaitingForPlayers += Low;
        ServerEvents.WaitingForPlayers += High;
        ServerEvents.WaitingForPlayers += Lowest;
        ServerEvents.WaitingForPlayers += Highest;
        ServerEvents.WaitingForPlayers += MediumNoAttribute;
        ServerEvents.WaitingForPlayers += Medium;
        CustomHandlersManager.RegisterEventsHandler(handler);
        CustomHandlersManager.RegisterEventsHandler(anotherExample);
        ServerEvents.MapGenerated += Generated;
    }

    public override void Disable()
    {
        ServerEvents.WaitingForPlayers -= Low;
        ServerEvents.WaitingForPlayers -= High;
        ServerEvents.WaitingForPlayers -= Lowest;
        ServerEvents.WaitingForPlayers -= Highest;
        ServerEvents.WaitingForPlayers -= MediumNoAttribute;
        ServerEvents.WaitingForPlayers -= Medium;
        CustomHandlersManager.UnregisterEventsHandler(handler);
        CustomHandlersManager.UnregisterEventsHandler(anotherExample);
        ServerEvents.MapGenerated -= Generated;
    }

    [EventPriority(LoadPriority.High)]
    private static void Generated(MapGeneratedEventArgs args)
    {
        Logger.Info("GeneratedHigh!");
    }

    [EventPriority(LoadPriority.Highest)]
    private static void Highest()
    {
        Logger.Info("Highest!");
    }

    [EventPriority(LoadPriority.High)]
    private static void High()
    {
        Logger.Info("High!");
    }

    [EventPriority(LoadPriority.Medium)]
    private static void Medium()
    {
        Logger.Info("Medium!");
    }

    private static void MediumNoAttribute()
    {
        Logger.Info("Medium No Attribute!");
    }

    [EventPriority(LoadPriority.Low)]
    private static void Low()
    {
        Logger.Info("Low!");
    }

    [EventPriority(LoadPriority.Lowest)]
    private static void Lowest()
    {
        Logger.Info("Lowest!");
    }
}