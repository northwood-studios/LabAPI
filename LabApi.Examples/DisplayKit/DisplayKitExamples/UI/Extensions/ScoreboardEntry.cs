using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Extensions;

/// <summary>
/// Entry row for the scoreboard.
/// </summary>
public class ScoreboardEntry : IDisposable
{
    public DisplayElement Element { get; }

    public DisplayText Name { get; }
    public DisplayText Score { get; }

    public ScoreboardEntry(DisplayElement playersList, string name, int score)
    {
        Element = playersList.AddElement()
            .FlexRow()
            .JustifyContent(Justify.SpaceBetween)
            .WithPadding(5,0)
            .WithBorderBottom(1, new Color(0.3f, 0.3f, 0.3f));

        Name = Element.AddText(name, Color.white);

        Score = Element.AddText($"{score} XP", Color.cyan, FontType.RobotoBold);
    }

    /// <summary>
    /// Cleanup the row entry.
    /// </summary>
    public void Dispose()
    {
        Element.Remove();
    }
}
