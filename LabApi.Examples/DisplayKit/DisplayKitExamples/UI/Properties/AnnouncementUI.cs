using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Properties;

/// <summary>
/// Handles announcements for joining players.
/// </summary>
public class AnnouncementUI : CustomEventsHandler, IDisposable
{
    private DisplayCanvas? _canvas;
    private DisplayText? _announcementText;

    private CoroutineHandle _handle;

    /// <inheritdoc />
    public override void OnServerWaitingForPlayers()
    {
        _canvas = DisplayCanvas.Create();
        _canvas.DefaultVisibility = CanvasVisibility.Hidden;
        _canvas.SortOrder = 200;

        DisplayElement backgroundPanel = _canvas.AddElement();
        backgroundPanel.Position.Position = Position.Absolute;
        backgroundPanel.Position.Top = 100f;
        backgroundPanel.Position.Left = Length.Percent(50f);
        backgroundPanel.Transform.Translate = new Translate(new Length(-250), new Length(0));
        backgroundPanel.Size.Width = 500f;
        backgroundPanel.Size.Height = 80f;
        backgroundPanel.Background.Color = new Color(0, 0, 0, 0.85f);
        backgroundPanel.Border.Color = Color.cyan;
        backgroundPanel.Border.Width = 3f;
        backgroundPanel.Border.Radius = 10f;
        backgroundPanel.Align.AlignItems = Align.Center;
        backgroundPanel.Align.JustifyContent = Justify.Center;

        _announcementText = backgroundPanel.AddText();
        _announcementText.Text.Font = FontType.RobotoBold;
        _announcementText.Text.FontSize = 24f;
        _announcementText.Text.Color = Color.white;
        _announcementText.Text.Align = TextAnchor.MiddleCenter;

        _canvas.Spawn();
    }

    /// <inheritdoc />
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        ShowAnnouncement($"Player {ev.Player.Nickname} has joined the game!");
    }

    /// <inheritdoc />
    public override void OnServerRoundStarted()
    {
        ShowAnnouncement("Round started!");
    }

    /// <inheritdoc />
    public override void OnServerRoundRestarted()
    {
        Dispose();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _canvas?.Destroy();
        _canvas = null;
    }

    private void ShowAnnouncement(string message, float duration = 5f)
    {
        if (_announcementText == null || _canvas == null)
            return;

        if (_handle.IsValid)
            Timing.KillCoroutines(_handle);

        _announcementText.Content = message;
        _canvas.Show();
        _handle = Timing.CallDelayed(duration, () => _canvas?.Hide());
    }
}
