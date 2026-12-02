using System;
using System.Collections.Generic;
using System.Linq;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Properties;

/// <summary>
/// A permanently shown scoreboard example.
/// </summary>
public class ScoreboardUI : CustomEventsHandler, IDisposable
{
    public Dictionary<Player, ScoreData> Scores { get; } = [];
    public List<ScoreboardEntry> Entries { get; } = [];

    private DisplayCanvas? _scoreCanvas;
    private DisplayElement? _playersList;

    private CoroutineHandle _handle;

    /// <inheritdoc />
    public override void OnServerWaitingForPlayers()
    {
        _handle = Timing.RunCoroutine(UpdateLoop());

        _scoreCanvas = DisplayCanvas.Create();
        _scoreCanvas.DefaultVisibility = CanvasVisibility.Visible;
        _scoreCanvas.SortOrder = 50;

        DisplayElement mainContainer = _scoreCanvas.AddElement();
        mainContainer.Position.Position = Position.Absolute;
        mainContainer.Position.Top = 100f;
        mainContainer.Position.Right = 50f;
        mainContainer.Size.Width = 300f;
        mainContainer.Background.Color = new Color(0, 0, 0, 0.8f);
        mainContainer.Border.Color = Color.white;
        mainContainer.Border.Width = 2f;
        mainContainer.Border.Radius = 10f;

        mainContainer.Spacing.PaddingTop = 15f;
        mainContainer.Spacing.PaddingBottom = 15f;
        mainContainer.Spacing.PaddingLeft = 15f;
        mainContainer.Spacing.PaddingRight = 15f;

        mainContainer.Flex.Direction = FlexDirection.Column;

        // Header
        DisplayElement headerPanel = mainContainer.AddElement();
        headerPanel.Flex.Direction = FlexDirection.Row;
        headerPanel.Align.JustifyContent = Justify.Center;
        headerPanel.Spacing.PaddingBottom = 10f;
        headerPanel.Border.BottomWidth = 2f;
        headerPanel.Border.BottomColor = Color.gray;

        DisplayText titleText = headerPanel.AddText("SCOREBOARD");
        titleText.Text.Font = FontType.RobotoBold;
        titleText.Text.FontSize = 20f;
        titleText.Text.Color = Color.yellow;

        // List headers
        DisplayElement listHeader = mainContainer.AddElement();
        listHeader.Flex.Direction = FlexDirection.Row;
        listHeader.Align.JustifyContent = Justify.SpaceBetween;
        listHeader.Spacing.PaddingBottom = 5f;

        DisplayText nameHeader = listHeader.AddText("Player");
        nameHeader.Text.Font = FontType.RobotoBold;
        nameHeader.Text.Color = Color.gray;

        DisplayText scoreHeader = listHeader.AddText("Score");
        scoreHeader.Text.Font = FontType.RobotoBold;
        scoreHeader.Text.Color = Color.gray;

        // Player list container
        _playersList = mainContainer.AddElement();
        _playersList.Flex.Direction = FlexDirection.Column;
        _playersList.Flex.Grow = 1f;

        _scoreCanvas.Spawn();
    }

    /// <inheritdoc />
    public override void OnServerRoundRestarted()
    {
        Dispose();
    }

    /// <inheritdoc />
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        ScoreData data = new ScoreData(ev.Player);

        Scores.Add(ev.Player, data);

        Entries.Add(new ScoreboardEntry(_playersList!, ev.Player.Nickname, data.Score));
        UpdateEntries();
    }

    /// <inheritdoc />
    public override void OnPlayerLeft(PlayerLeftEventArgs ev)
    {
        if (!Scores.Remove(ev.Player))
            return;

        for (int i = Entries.Count - 1; i >= 0; i--)
        {
            ScoreboardEntry entry = Entries[i];
            if (entry.Name.Content != ev.Player.Nickname)
            {
                continue;
            }

            entry.Dispose();
            Entries.RemoveAt(i);
        }
        UpdateEntries();
    }

    public void Dispose()
    {
        Entries.Clear();
        Scores.Clear();
        _scoreCanvas?.Destroy();

        if (_handle.IsValid)
            Timing.KillCoroutines(_handle);
    }

    private IEnumerator<float> UpdateLoop()
    {
        while (true)
        {
            try
            {
                foreach (ScoreData sData in Scores.Values)
                {
                    sData.Score += 1;
                }

                UpdateEntries();
            }
            catch (Exception ex)
            {
                Debug.LogError("Error in ScoreboardUI UpdateLoop: " + ex);
            }

            yield return Timing.WaitForSeconds(0.5f);
        }
    }

    private void UpdateEntries()
    {
        List<ScoreData> sorted = Scores.Values.OrderByDescending(s => s.Score).ToList();

        for (int i = 0; i < Entries.Count; i++)
        {
            ScoreboardEntry entry = Entries[i];
            entry.Name.Content = $"{sorted[i].Player.Nickname}";
            entry.Score.Content = $"{sorted[i].Score} XP";
        }
    }
}
