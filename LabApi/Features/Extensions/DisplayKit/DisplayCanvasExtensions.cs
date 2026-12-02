using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Wrappers;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

/// <summary>
/// Extensions for the <see cref="DisplayCanvas"/> class.
/// </summary>
public static class DisplayCanvasExtensions
{
    /// <param name="canvas">The canvas to modify.</param>
    extension(DisplayCanvas canvas)
    {
        /// <summary>
        /// Creates a canvas that expands to fill the entire screen.
        /// </summary>
        /// <returns>A new <see cref="DisplayCanvas"/>.</returns>
        public static DisplayCanvas CreateFullscreen()
            => DisplayCanvas.Create().FillContainer();

        /// <summary>
        /// Creates a canvas that expands to fill the entire screen.
        /// </summary>
        /// <returns>A new <see cref="DisplayCanvas"/>.</returns>
        public static DisplayCanvas CreateFullscreen(Color backgroundColor)
            => DisplayCanvas.CreateFullscreen().WithBackground(backgroundColor);

        /// <summary>
        /// Creates a canvas with the specified dimensions.
        /// </summary>
        /// <param name="width">The width of the canvas.</param>
        /// <param name="height">The height of the canvas.</param>
        /// <returns>A new <see cref="DisplayCanvas"/>.</returns>
        public static DisplayCanvas CreateWithSize(Length width, Length height)
            => DisplayCanvas.Create().WithSize(width, height);

        /// <summary>
        /// Spawns the canvas for a single player.
        /// </summary>
        /// <param name="player">The player to create the canvas for.</param>
        /// <remarks>The canvas won't be spawned if <see cref="Player.IsPlayer"/> is <see langword="false"/>.</remarks>
        public void Spawn(Player player)
        {
            if (player.IsPlayer)
            {
                canvas.Spawn(player.ReferenceHub);
            }
        }

        /// <summary>
        /// Hides the canvas from a specific player.
        /// </summary>
        /// <param name="player">The player to show the canvas for.</param>
        /// <returns>Whether the visibility change was applied.</returns>
        /// <remarks>If <see cref="Player.IsPlayer"/> is <see langword="false"/>, visibility won't be changed.</remarks>
        public bool Show(Player player)
            => player.IsPlayer && canvas.Show(player.ReferenceHub);

        /// <summary>
        /// Shows the canvas to a specific player.
        /// </summary>
        /// <param name="player">The player to hide the canvas for.</param>
        /// <returns>Whether the visibility change was applied.</returns>
        /// <remarks>If <see cref="Player.IsPlayer"/> is <see langword="false"/>, visibility won't be changed.</remarks>
        public bool Hide(Player player)
            => player.IsPlayer && canvas.Hide(player.ReferenceHub);

        /// <summary>
        /// Sets the visibility of the canvas for a specific player.
        /// </summary>
        /// <param name="player">The player to change the visibility for.</param>
        /// <param name="visible">True to show the canvas, false to hide it.</param>
        /// <returns>Whether the visibility change was applied.</returns>
        /// <remarks>If <see cref="Player.IsPlayer"/> is <see langword="false"/>, visibility won't be changed.</remarks>
        public bool SetVisibility(Player player, bool visible)
            => player.IsPlayer && canvas.SetVisibility(player.Connection.connectionId, visible);

        /// <summary>
        /// Sets the <see cref="DisplayCanvas.SortOrder"/> property.
        /// </summary>
        /// <param name="sortOrder">
        /// A canvas with a higher sorting order is displayed above one with a lower sorting order.
        /// In the case of identical sorting order, an older canvas is drawn first, appearing behind new ones.
        /// </param>
        /// <returns>The <see cref="DisplayCanvas"/> itself.</returns>
        public DisplayCanvas WithSortOrder(int sortOrder)
        {
            canvas.SortOrder = sortOrder;
            return canvas;
        }

        /// <summary>
        /// Sets the <see cref="DisplayCanvas.DefaultVisibility"/> to <see cref="CanvasVisibility.Hidden"/>.
        /// </summary>
        /// <returns>The <see cref="DisplayCanvas"/> itself.</returns>
        /// <remarks>You will still need to spawn the canvas for clients to construct it.</remarks>
        public DisplayCanvas HideByDefault()
        {
            canvas.DefaultVisibility = CanvasVisibility.Hidden;
            return canvas;
        }
    }
}
