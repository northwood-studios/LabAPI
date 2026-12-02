using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Extensions;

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
        _canvas = DisplayCanvas.Create()
            .HideByDefault()
            .WithSortOrder(200);

        DisplayElement backgroundPanel = _canvas.AddElement()
            .PositionAbsolute()
            .PlaceTopLeft(100, Length.Percent(50))
            .TranslateX(-250)
            .WithSize(500, 80)
            .WithBackground(new Color(0, 0, 0, 0.85f))
            .WithBorder(3, Color.cyan)
            .WithBorderRadius(10)
            .JustifyContentCenter()
            .AlignItemsCenter();

        _announcementText = backgroundPanel.AddCenteredText("", Color.white, 24, FontType.RobotoBold);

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

        if (_handle.IsValid)
            Timing.KillCoroutines(_handle);
    }

    private void ShowAnnouncement(string message, float duration = 5f)
    {
        if (_announcementText == null || _canvas == null)
            return;

        _announcementText.Content = message;
        _canvas.Show();
        _handle = Timing.CallDelayed(duration, () => _canvas?.Hide());
    }
}
