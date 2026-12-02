using DisplayKit.Elements;
using DisplayKit.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="DisplayElement"/> class.
/// </summary>
public static class DisplayElementExtensions
{
    /// <param name="element">The parent to add a new element to.</param>
    extension(DisplayElement element)
    {
        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, FontType fontType)
        {
            DisplayText text = element.AddText(content);
            text.Text.Font = fontType;
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="fontType">The font to use.</param>
        /// <param name="fontSize">The font size.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, FontType fontType, Length fontSize)
        {
            DisplayText text = element.AddText(content);
            text.Text.Font(fontType).FontSize(fontSize);
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, Color color)
        {
            DisplayText text = element.AddText(content);
            text.Text.Color = color;
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, Color color, FontType fontType)
        {
            DisplayText text = element.AddText(content);
            text.Text.Color(color).Font(fontType);
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontSize">The font size.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, Color color, Length fontSize)
        {
            DisplayText text = element.AddText(content);
            text.Text.Color(color).FontSize(fontSize);
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontSize">The font size.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddText(string content, Color color, Length fontSize, FontType fontType)
        {
            DisplayText text = element.AddText(content);
            text.Text.Color(color).FontSize(fontSize).Font(fontType);
            return text;
        }

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, FontType fontType)
            => element.AddText(content, fontType).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content = "")
            => element.AddText(content).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="fontType">The font to use.</param>
        /// <param name="fontSize">The font size.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, FontType fontType, Length fontSize)
            => element.AddText(content, fontType, fontSize).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, Color color)
            => element.AddText(content, color).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, Color color, FontType fontType)
            => element.AddText(content, color, fontType).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontSize">The font size.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, Color color, Length fontSize)
            => element.AddText(content, color, fontSize).CenterText();

        /// <summary>
        /// Creates a new <see cref="DisplayText"/> element with <see cref="TextAnchor.MiddleCenter">TextAnchor.MiddleCenter</see>.
        /// </summary>
        /// <param name="content">The content in the element.</param>
        /// <param name="color">The color of the text.</param>
        /// <param name="fontSize">The font size.</param>
        /// <param name="fontType">The font to use.</param>
        /// <returns>A new <see cref="DisplayText"/> element.</returns>
        public DisplayText AddCenteredText(string content, Color color, Length fontSize, FontType fontType)
            => element.AddText(content, color, fontSize, fontType).CenterText();

        /// <summary>
        /// Creates a new empty element with the specified size.
        /// </summary>
        /// <param name="width">The width of the new element.</param>
        /// <param name="height">The height of the new element.</param>
        /// <returns>A new <see cref="DisplayElement"/>.</returns>
        public DisplayElement AddElement(Length width, Length height)
            => element.AddElement().WithSize(width, height);

        /// <summary>
        /// Creates a new empty element with the specified size.
        /// </summary>
        /// <param name="width">The width of the new element.</param>
        /// <param name="height">The height of the new element.</param>
        /// <param name="backgroundColor">The background color of the new element.</param>
        /// <returns>A new <see cref="DisplayElement"/>.</returns>
        public DisplayElement AddElement(Length width, Length height, Color backgroundColor)
            => element.AddElement(width, height).WithBackground(backgroundColor);

        /// <summary>
        /// Creates a new empty element with the specified size.
        /// </summary>
        /// <param name="backgroundColor">The background color of the new element.</param>
        /// <returns>A new <see cref="DisplayElement"/>.</returns>
        public DisplayElement AddElement(Color backgroundColor)
            => element.AddElement().WithBackground(backgroundColor);

        /// <summary>
        /// Creates a new empty element that fills the available space in the current element.
        /// </summary>
        /// <returns>A new <see cref="DisplayElement"/>.</returns>
        public DisplayElement AddFullSizeElement()
            => element.AddElement().FillContainer();

        /// <summary>
        /// Creates a new empty element that fills the available space in the current element.
        /// </summary>
        /// <param name="backgroundColor">The background color of the new element.</param>
        /// <returns>A new <see cref="DisplayElement"/>.</returns>
        public DisplayElement AddFullSizeElement(Color backgroundColor)
            => element.AddFullSizeElement().WithBackground(backgroundColor);
    }
}
