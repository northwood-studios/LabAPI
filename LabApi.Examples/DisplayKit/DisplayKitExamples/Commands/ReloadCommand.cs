using System;
using CommandSystem;

namespace DisplayKitExamples.Commands;

public sealed class ReloadCommand : ICommand
{
    public string Command => "reload";

    public string[] Aliases { get; } = ["r"];

    public string Description => "Reloads all active examples";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        int reloaded = ExampleManager.ReloadActive();
        response = $"Reloaded {reloaded} example{(reloaded == 1 ? "" : "s")}";
        return true;
    }

}
