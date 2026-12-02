using System;
using CommandSystem;

namespace DisplayKitExamples.Commands;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public sealed class DisplayKitExampleCommand : ParentCommand
{
    public override string Command => "DisplayKitExample";
    
    public override string[] Aliases { get; } = ["dke"];

    public override string Description => "Manages DisplayKit examples";

    public DisplayKitExampleCommand()
    {
        LoadGeneratedCommands();
    }

    public override void LoadGeneratedCommands()
    {
        RegisterCommand(new EnableCommand());
        RegisterCommand(new DisableCommand());
        RegisterCommand(new ImplementationCommand());
        RegisterCommand(new ReloadCommand());
    }

    protected override bool ExecuteParent(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = "You must specify a subcommand (enable/disable/implementation/reload)!";
        return false;
    }

}
