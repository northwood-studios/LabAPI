using System;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace DisplayKitExamples;

/// <summary>
/// A plugin showcasing DisplayKit example use cases.
/// </summary>
public class DisplayKitExamplesPlugin : Plugin
{
    public override string Name => "DisplayKitExamples";
    
    public override string Description => "Toggleable example use cases for DisplayKit";
    
    public override string Author => "Northwood";

    public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);

    /// <inheritdoc />
    public override void Enable()
    {
        foreach (ExampleName example in EnumUtils<ExampleName>.Values)
        {
            ExampleManager.Enable(example);
        }
    }

    /// <inheritdoc />
    public override void Disable()
    {
        foreach (ExampleName example in EnumUtils<ExampleName>.Values)
        {
            ExampleManager.Disable(example);
        }
    }
}
