using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Properties;

/// <summary>
/// Player health and canvas data.
/// </summary>
public class PlayerHealthUI : IDisposable
{
    public static PlayerHealthUI Create(Player player)
    {
        DisplayCanvas canvas = DisplayCanvas.Create();

        canvas.SortOrder = 100;
        canvas.Align.AlignItems = Align.Center;
        canvas.Position.Top = 20;
        canvas.Size.Width = Length.Percent(100); // height stays automatic

        DisplayText text = canvas.AddText("100 / 100");
        text.Text.Font = FontType.RobotoBold;
        text.Text.FontSize = 18f;
        text.Text.Color = Color.white;

        DisplayElement background = canvas.AddElement();
        background.Position.Top = 10;
        background.Size.Width = 400f;
        background.Size.Height = 30f;
        background.Background.Color = new Color(0.2f, 0.2f, 0.2f);
        background.Border.Color = Color.white;
        background.Border.Width = 2f;
        background.Border.Radius = 5f;

        DisplayElement fill = background.AddElement();
        fill.Flex.Grow = 1f;
        fill.Background.Color = Color.green;
        fill.Border.Radius = 2.5f;

        canvas.Spawn(player);

        return new PlayerHealthUI(player, canvas, background, fill, text);
    }

    public Player Player { get; }
    public DisplayCanvas Canvas { get; }

    public DisplayElement Background { get; }
    public DisplayElement Fill { get; }
    public DisplayText HealthText { get; }

    public float CurrentHealth { get; private set; }
    public float CurrentMaxHealth { get; private set; }

    private PlayerHealthUI(Player player, DisplayCanvas canvas, DisplayElement background, DisplayElement fill, DisplayText healthText)
    {
        Player = player;
        Canvas = canvas;
        Background = background;
        Fill = fill;
        HealthText = healthText;
    }

    public void Update()
    {
        if (CurrentHealth == Player.Health && CurrentMaxHealth == Player.MaxHealth)
        {
            return;
        }

        CurrentHealth = Player.Health;
        CurrentMaxHealth = Player.MaxHealth;

        HealthText.Content = $"{CurrentHealth:F0} / {CurrentMaxHealth:F0}";

        // Update bar width
        float healthPercent = CurrentHealth / CurrentMaxHealth;
        Fill.Size.Width = Length.Percent(healthPercent * 100f);

        // Change color based on health
        if (healthPercent > 0.6f)
            Fill.Background.Color = Color.green;
        else if (healthPercent > 0.3f)
            Fill.Background.Color = Color.yellow;
        else
            Fill.Background.Color = Color.red;
    }

    /// <inheritdoc />
    public void Dispose() => Canvas.Destroy();

}
