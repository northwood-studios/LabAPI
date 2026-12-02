using System;
using CommandSystem;

namespace DisplayKitExamples.Commands;

public sealed class DisableCommand : ICommand
{
    public string Command => "disable";

    public string[] Aliases { get; } = ["d"];

    public string Description => "Disables a DisplayKit example";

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

        bool success = ExampleManager.Disable(example);
        response = success ? $"Example {example} has been disabled." : $"Example {example} is already disabled.";
        return success;
    }

}
