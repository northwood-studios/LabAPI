using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using UnityEngine;

namespace DisplayKitExamples.UI.Extensions;

/// <summary>
/// Example of showing UI when a player joins the server.
/// </summary>
public class WelcomeUI : CustomEventsHandler, IDisposable
{
    private DisplayCanvas? _canvas;

    /// <inheritdoc />
    public override void OnServerWaitingForPlayers()
    {
        _canvas = DisplayCanvas.CreateFullscreen()
            .CenterChildren();

        _canvas.AddCenteredText("Welcome to the Server!", Color.white, 48, FontType.RobotoBold)
            .WithTextShadow(Color.black, new Vector2(3, 3), 5);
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
