using System;
using CommandSystem;

namespace DisplayKitExamples.Commands;

public sealed class EnableCommand : ICommand
{
    public string Command => "enable";

    public string[] Aliases { get; } = ["e"];

    public string Description => "Enables a DisplayKit example";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (arguments.Count == 0)
        {
            response = $"You must specify an example name! Valid options: {string.Join(", ", EnumUtils<ExampleName>.Names)}";
            return false;
        }

        if (!Enum.TryParse(arguments.At(0), true, out ExampleName example))
        {
            response = $"Invalid example name! Valid options: {string.Join(", ", EnumUtils<ExampleName>.Names)}";
            return false;
        }

        bool success = ExampleManager.Enable(example);
        response = success ? $"Example {example} has been enabled." : $"Example {example} is already enabled.";
        return success;
    }

}
