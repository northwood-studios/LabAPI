using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Attributes;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins.Enums;

namespace PriorityExamplePlugin;

internal class ExampleHandler : CustomEventsHandler
{
    [EventPriority(LoadPriority.Highest)]
    public override void OnServerWaitingForPlayers()
    {
        Logger.Info("Highest!");
    }

    public override void OnServerMapGenerated(MapGeneratedEventArgs ev)
    {
        Logger.Info("OnServerMapGenerated Medium!");
    }
}
