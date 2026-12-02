using System;
using CommandSystem;

namespace DisplayKitExamples.Commands;

public sealed class ImplementationCommand : ICommand
{
    public static bool UseExtensions { get; private set; }
    
    public string Command => "implementation";

    public string[] Aliases { get; } = ["i"];

    public string Description => "Toggles which implementation to use";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        UseExtensions = !UseExtensions;
        response = $"Newly enabled examples will be implemented with {(UseExtensions ? "extension members" : "classic property setters")}";
        return true;
    }

}
