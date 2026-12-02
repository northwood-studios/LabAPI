using System;
using System.Collections.Generic;
using System.Linq;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Extensions;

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

        _scoreCanvas = DisplayCanvas.Create().WithSortOrder(50);

        DisplayElement mainContainer = _scoreCanvas.AddElement(new Color(0, 0, 0, 0.8f))
            .PositionAbsolute()
            .PlaceTopRight(100,50)
            .WithWidth(300)
            .WithBorder(2, Color.white)
            .WithBorderRadius(10)
            .WithPadding(15)
            .FlexColumn();

        // Header
        DisplayElement headerPanel = mainContainer.AddElement()
            .FlexRow()
            .JustifyContentCenter()
            .WithPaddingBottom(10)
            .WithBorderBottom(2, Color.gray);

        headerPanel.AddText("SCOREBOARD", Color.yellow, 20, FontType.RobotoBold);

        // List headers
        DisplayElement listHeader = mainContainer.AddElement()
            .FlexRow()
            .JustifyContent(Justify.SpaceBetween)
            .WithPaddingBottom(5);

        listHeader.AddText("Player", Color.gray, FontType.RobotoBold);

        listHeader.AddText("Score", Color.gray, FontType.RobotoBold);

        // Player list container
        _playersList = mainContainer.AddFullSizeElement().FlexColumn();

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

    /// <inheritdoc />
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
