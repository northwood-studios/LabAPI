using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace LabApi.SourceGenerators.Tests;

public class EventSourceGeneratorTests
{

    private const string SourceClassText = $$"""
                                           using System;
                                           using {{Core.EventHandlerNamespace}};

                                           namespace {{Core.EventHandlerNamespace}}
                                           {
                                               public static partial class Scp079Events
                                               {
                                                   public static LabEvent<Scp079GainingExperienceEventArgs> GainingExperience = new();
                                                   public static LabEvent<Scp079GainedExperienceEventArgs> GainedExperience = new();
                                               }
                                               
                                               public static partial class ServerEvents
                                               {
                                                   public static LabEvent WaitingForPlayers = new();
                                                   
                                                   [Obsolete("Use RoundEnding2 instead.", true)]
                                                   public static LabEvent<RoundEndingEventArgs> RoundEnding = new();
                                               }
                                           }

                                           namespace {{Core.EventArgumentsNamespace}}.Scp079Events
                                           {
                                               public class Scp079GainingExperienceEventArgs : EventArgs { }
                                               public class Scp079GainedExperienceEventArgs : EventArgs { }
                                           }

                                           namespace {{Core.EventArgumentsNamespace}}.ServerEvents
                                           {
                                               [Obsolete("Use RoundEndingEventArgs2 instead.", true)]
                                               public class RoundEndingEventArgs : EventArgs { }
                                           }
                                           """;

    private static readonly Dictionary<string, string> ExpectedGeneratedFiles = new ()
    {
        {
            "Scp079Events.EventInvokers.g.cs",
            $$"""
            using System;
            using System.Collections.Generic;
            using {{Core.EventArgumentsNamespace}}.Scp079Events;

            namespace {{Core.EventHandlerNamespace}};

            /// <inheritdoc />
            public static partial class Scp079Events
            {
                /// <summary>
                /// Invokes the <see cref="GainingExperience"/> event.
                /// </summary>
                /// <param name="{{Core.EventArgsName}}">The <see cref="Scp079GainingExperienceEventArgs"/> of the event.</param>
                public static void OnGainingExperience(Scp079GainingExperienceEventArgs {{Core.EventArgsName}}) => GainingExperience.Invoke({{Core.EventArgsName}});

                /// <summary>
                /// Invokes the <see cref="GainedExperience"/> event.
                /// </summary>
                /// <param name="{{Core.EventArgsName}}">The <see cref="Scp079GainedExperienceEventArgs"/> of the event.</param>
                public static void OnGainedExperience(Scp079GainedExperienceEventArgs {{Core.EventArgsName}}) => GainedExperience.Invoke({{Core.EventArgsName}});
            }
            """
        },
        {
            "ServerEvents.EventInvokers.g.cs",
            $$"""
            using System;
            using System.Collections.Generic;
            using {{Core.EventArgumentsNamespace}}.ServerEvents;

            namespace {{Core.EventHandlerNamespace}};

            /// <inheritdoc />
            public static partial class ServerEvents
            {
                /// <summary>
                /// Invokes the <see cref="WaitingForPlayers"/> event.
                /// </summary>
                public static void OnWaitingForPlayers() => WaitingForPlayers.Invoke();
            
                /// <summary>
                /// Invokes the <see cref="RoundEnding"/> event.
                /// </summary>
                /// <param name="{{Core.EventArgsName}}">The <see cref="RoundEndingEventArgs"/> of the event.</param>
                [Obsolete("Use RoundEnding2 instead.", true)]
                public static void OnRoundEnding(RoundEndingEventArgs {{Core.EventArgsName}}) => RoundEnding.Invoke({{Core.EventArgsName}});
            }
            """
        },
        {
            "CustomHandlersManager.g.cs",
            $$"""
            using System;
            using {{Core.EventHandlerNamespace}};

            namespace {{Core.CustomHandlersNamespace}};

            public static partial class CustomHandlersManager
            {
                static partial void RegisterEvents<T>(T handler, Type handlerType) where T : CustomEventsHandler
                {
                    CheckEvent(handler, handlerType, nameof(CustomEventsHandler.OnScp079GainingExperience), typeof(Scp079Events), nameof(Scp079Events.GainingExperience));
                    CheckEvent(handler, handlerType, nameof(CustomEventsHandler.OnScp079GainedExperience), typeof(Scp079Events), nameof(Scp079Events.GainedExperience));
                    CheckEvent(handler, handlerType, nameof(CustomEventsHandler.OnServerWaitingForPlayers), typeof(ServerEvents), nameof(ServerEvents.WaitingForPlayers));
            {{Core.DisableObsoleteWarning}}
                    CheckEvent(handler, handlerType, nameof(CustomEventsHandler.OnServerRoundEnding), typeof(ServerEvents), nameof(ServerEvents.RoundEnding));
            {{Core.RestoreObsoleteWarning}}
                }
            }
            """
        }
    };

    [Fact]
    public void CustomEventHandlerSourceGenerator_GeneratesExpectedCode()
    {
        EventSourceGenerator generator = new ();

        CSharpGeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

        Compilation compilation = CSharpCompilation.Create(nameof(EventSourceGeneratorTests),
            new[] { CSharpSyntaxTree.ParseText(SourceClassText) },
            new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location)
            });

        // Run generators and retrieve all results.
        GeneratorDriverRunResult runResult = driver.RunGenerators(compilation).GetRunResult();

        // Check for each expected generated file
        foreach (KeyValuePair<string, string> expectedGeneratedFile in ExpectedGeneratedFiles)
        {
            SyntaxTree generatedFileSyntax = runResult.GeneratedTrees.Single(t => t.FilePath.EndsWith(expectedGeneratedFile.Key));
            Assert.Equal(expectedGeneratedFile.Value, generatedFileSyntax.GetText().ToString(), ignoreLineEndingDifferences: true);
        }
    }
}