using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Properties;

/// <summary>
/// Example of showing UI when a player joins the server.
/// </summary>
public class WelcomeUI : CustomEventsHandler, IDisposable
{
    private DisplayCanvas? _canvas;

    /// <inheritdoc />
    public override void OnServerWaitingForPlayers()
    {
        _canvas = DisplayCanvas.Create();

        _canvas.Flex.Grow = 1f;

        DisplayText welcomeText = _canvas.AddText("Welcome to the Server!");
        welcomeText.Text.Font = FontType.RobotoBold;
        welcomeText.Text.FontSize = 48f;
        welcomeText.Text.Color = Color.white;
        welcomeText.Text.Align = TextAnchor.MiddleCenter;
        welcomeText.Text.TextShadow = new TextShadow
        {
            color = Color.black,
            offset = new Vector2(3, 3),
            blurRadius = 5f
        };

        // Center using flex on canvas
        _canvas.Align.AlignItems = Align.Center;
        _canvas.Align.JustifyContent = Justify.Center;
    }

    /// <inheritdoc />
    public override void OnServerRoundRestarted() => Dispose();

    /// <inheritdoc />
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        _canvas?.Spawn(ev.Player);

        Timing.CallDelayed(7f, () =>
        {
            _canvas?.Hide(ev.Player);
        }, ev.Player.GameObject); // cancel the call if the player leaves
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _canvas?.Destroy();
        _canvas = null;
    }
}
