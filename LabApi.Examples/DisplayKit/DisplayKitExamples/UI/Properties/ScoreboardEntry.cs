using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Properties;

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
        Element = playersList.AddElement();
        Element.Flex.Direction = FlexDirection.Row;
        Element.Align.JustifyContent = Justify.SpaceBetween;
        Element.Spacing.PaddingTop = 5f;
        Element.Spacing.PaddingBottom = 5f;
        Element.Border.BottomWidth = 1f;
        Element.Border.BottomColor = new Color(0.3f, 0.3f, 0.3f);

        Name = Element.AddText(name);
        Name.Text.Color = Color.white;

        Score = Element.AddText($"{score} XP");
        Score.Text.Color = Color.cyan;
        Score.Text.Font = FontType.RobotoMonoBold;
    }

    /// <summary>
    /// Cleanup the row entry.
    /// </summary>
    public void Dispose()
    {
        Element.Remove();
    }
}
