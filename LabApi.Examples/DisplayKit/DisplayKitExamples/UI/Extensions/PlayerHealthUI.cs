using System;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using UnityEngine;
using UnityEngine.UIElements;

namespace DisplayKitExamples.UI.Extensions;

/// <summary>
/// Player health and canvas data.
/// </summary>
public class PlayerHealthUI : IDisposable
{

    public static PlayerHealthUI Create(Player player)
    {
        DisplayCanvas canvas = DisplayCanvas.Create()
            .WithSortOrder(100)
            .AlignItemsCenter()
            .WithTop(20)
            .WithWidth(Length.Percent(100)); // height stays automatic

        DisplayText text = canvas.AddText("100 / 100", Color.white, 18, FontType.RobotoBold);

        DisplayElement background = canvas.AddElement()
            .WithTop(10)
            .WithBackground(new Color(0.2f, 0.2f, 0.2f))
            .WithSize(400, 30)
            .WithBorder(2, Color.white)
            .WithBorderRadius(5);

        DisplayElement fill = background.AddFullSizeElement()
            .WithBackground(Color.green)
            .WithBorderRadius(2.5f);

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
        float healthRatio = CurrentHealth / CurrentMaxHealth;
        Fill.WithWidthRatio(healthRatio);

        // Change color based on health
        Fill.WithBackground(healthRatio switch
        {
            > 0.6f => Color.green,
            > 0.3f => Color.yellow,
            _ => Color.red
        });
    }

    /// <inheritdoc />
    public void Dispose() => Canvas.Destroy();

}
