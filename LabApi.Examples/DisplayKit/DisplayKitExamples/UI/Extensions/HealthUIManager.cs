using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;

namespace DisplayKitExamples.UI.Extensions;

/// <summary>
/// Handler for custom health UI for all players.
/// </summary>
public class HealthUIManager : CustomEventsHandler, IDisposable
{
    private readonly Dictionary<Player, PlayerHealthUI> _playerHealths = [];

    private CoroutineHandle _handle;

    public HealthUIManager()
    {
        foreach (Player player in Player.ReadyList)
        {
            Register(player);
        }
    }

    private IEnumerator<float> UpdateLoop()
    {
        while (true)
        {
            try
            {
                foreach (PlayerHealthUI ui in _playerHealths.Values)
                {
                    ui.Update();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error in HealthUIManager UpdateLoop: " + ex);
            }

            yield return Timing.WaitForSeconds(0.5f);
        }
    }

    /// <inheritdoc />
    public override void OnServerWaitingForPlayers()
    {
        _handle = Timing.RunCoroutine(UpdateLoop());
    }

    /// <inheritdoc />
    public override void OnServerRoundRestarted()
    {
        // Clean up canvases, too
        Dispose();
    }

    /// <inheritdoc />
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        Register(ev.Player);
    }

    /// <inheritdoc />
    public override void OnPlayerLeft(PlayerLeftEventArgs ev)
    {
        if (!_playerHealths.TryGetValue(ev.Player, out PlayerHealthUI ui))
        {
            return;
        }

        ui.Dispose();
        _playerHealths.Remove(ev.Player);
    }

    private void Register(Player player)
    {
        PlayerHealthUI ui = PlayerHealthUI.Create(player);
        _playerHealths.Add(player, ui);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach (PlayerHealthUI ui in _playerHealths.Values)
        {
            ui.Dispose();
        }

        _playerHealths.Clear();
        Timing.KillCoroutines(_handle);
    }
}
