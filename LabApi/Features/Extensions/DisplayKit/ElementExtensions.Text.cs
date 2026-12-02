using DisplayKit.Data;
using DisplayKit.Enums;
using DisplayKit.Interfaces;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1601
#pragma warning disable SA1629

public static partial class ElementExtensions
{
    extension<T>(T element)
        where T : IDisplayElement
    {
        /// <include file="Text.xml" path="doc/Font/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithFont(FontType font)
        {
            element.Text.Font = font;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="TextData.FontSize"/> and <see cref="TextData.Font"/> properties.
        /// </summary>
        /// <include file="Text.xml" path="doc/FontSize/param" />
        /// <include file="Text.xml" path="doc/Font/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithFont(Length size, FontType font)
        {
            element.Text.FontSize(size).Font(font);
            return element;
        }

        /// <summary>
        /// Sets the <see cref="TextData.Color"/> and <see cref="TextData.Font"/> properties.
        /// </summary>
        /// <include file="Text.xml" path="doc/Color/param" />
        /// <include file="Text.xml" path="doc/Font/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithFont(Color color, FontType font)
        {
            element.Text.Color(color).Font(font);
            return element;
        }

        /// <summary>
        /// Sets the <see cref="TextData.Color"/>, <see cref="TextData.FontSize"/> and <see cref="TextData.Font"/> properties.
        /// </summary>
        /// <include file="Text.xml" path="doc/Color/param" />
        /// <include file="Text.xml" path="doc/FontSize/param" />
        /// <include file="Text.xml" path="doc/Font/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithFont(Color color, Length size, FontType font)
        {
            element.Text.Color(color).FontSize(size).Font(font);
            return element;
        }

        /// <include file="Text.xml" path="doc/Style/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithFontStyle(FontStyle style)
        {
            element.Text.FontStyle = style;
            return element;
        }

        /// <include file="Text.xml" path="doc/Align/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithTextAlign(TextAnchor anchor)
        {
            element.Text.Align = anchor;
            return element;
        }

        /// <include file="Text.xml" path="doc/Center/*" />
        /// <include file="Element.xml" path="returns" />
        public T CenterText()
        {
            element.Text.Center();
            return element;
        }

        /// <include file="Text.xml" path="doc/Wrap/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithTextWrap(WhiteSpace whiteSpace)
        {
            element.Text.Wrap = whiteSpace;
            return element;
        }

        /// <include file="Text.xml" path="doc/Overflow/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithTextOverflow(TextOverflow overflow)
        {
            element.Text.Overflow = overflow;
            return element;
        }

        /// <include file="Text.xml" path="doc/FontSize/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithFontSize(Length size)
        {
            element.Text.FontSize = size;
            return element;
        }

        /// <include file="Text.xml" path="doc/LetterSpacing/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithLetterSpacing(Length spacing)
        {
            element.Text.LetterSpacing = spacing;
            return element;
        }

        /// <include file="Text.xml" path="doc/WordSpacing/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithWordSpacing(Length spacing)
        {
            element.Text.WordSpacing = spacing;
            return element;
        }

        /// <include file="Text.xml" path="doc/ParagraphSpacing/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithParagraphSpacing(Length spacing)
        {
            element.Text.ParagraphSpacing = spacing;
            return element;
        }

        /// <include file="Text.xml" path="doc/Color/HTML/*" />
        /// <include file="Element.xml" path="returns" />
        public T WithTextColor(string htmlString)
        {
            element.Text.Color(htmlString);
            return element;
        }

        /// <include file="Text.xml" path="doc/Color/summary" />
        /// <include file="Text.xml" path="doc/Color/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithTextColor(Color color)
        {
            element.Text.Color = color;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="TextData.OutlineWidth"/> and <see cref="TextData.OutlineColor"/> properties.
        /// </summary>
        /// <include file="Text.xml" path="doc/OutlineWidth/param" />
        /// <include file="Text.xml" path="doc/OutlineColor/param" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextOutline(float width, Color color)
            => element.WithTextOutlineWidth(width).WithTextOutlineColor(color);

        /// <summary>
        /// Sets <see cref="TextData.OutlineWidth"/>, and sets <see cref="TextData.OutlineColor"/> if the provided color is valid.
        /// </summary>
        /// <include file="Text.xml" path="doc/OutlineWidth/param" />
        /// <include file="Text.xml" path="doc/OutlineColor/HTML/param" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextOutline(float width, string htmlString)
            => element.WithTextOutlineWidth(width).WithTextOutlineColor(htmlString);

        /// <include file="Text.xml" path="doc/OutlineWidth/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextOutlineWidth(float width)
        {
            element.Text.OutlineWidth = width;
            return element;
        }

        /// <include file="Text.xml" path="doc/OutlineColor/HTML/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/OutlineColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextOutlineColor(string htmlString)
        {
            element.Text.OutlineColor(htmlString);
            return element;
        }

        /// <include file="Text.xml" path="doc/OutlineColor/summary" />
        /// <include file="Text.xml" path="doc/OutlineColor/param" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/OutlineColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextOutlineColor(Color color)
        {
            element.Text.OutlineColor = color;
            return element;
        }

        /// <include file="Text.xml" path="doc/Shadow/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadow(TextShadow shadow)
        {
            element.Text.TextShadow = shadow;
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowParams/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadow(Color color, Vector2 offsetVector, float blurRadius)
        {
            element.Text.Shadow(color, offsetVector, blurRadius);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowColor/HTML/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/ShadowColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowColor(string htmlString)
        {
            element.Text.ShadowColor(htmlString);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowColor/summary" />
        /// <include file="Text.xml" path="doc/ShadowColor/param" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/ShadowColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowColor(Color color)
        {
            element.Text.ShadowColor(color);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowParams/param[@name='offsetVector']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowOffset(Vector2 offsetVector)
        {
            element.Text.ShadowOffset(offsetVector);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offset']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowOffset(float offset)
        {
            element.Text.ShadowOffset(offset);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offsetX']" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offsetY']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowOffset(float offsetX, float offsetY)
        {
            element.Text.ShadowOffset(offsetX, offsetY);
            return element;
        }

        /// <include file="Text.xml" path="doc/ShadowBlur/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public T WithTextShadowBlur(float radius)
        {
            element.Text.ShadowBlur(radius);
            return element;
        }
    }
}
