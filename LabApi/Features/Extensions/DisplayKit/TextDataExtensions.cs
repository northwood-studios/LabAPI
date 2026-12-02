using DisplayKit.Data;
using DisplayKit.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="TextData"/> class.
/// </summary>
public static class TextDataExtensions
{
    extension(TextData data)
    {
        /// <include file="Text.xml" path="doc/Font/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Font(FontType font)
        {
            data.Font = font;
            return data;
        }

        /// <include file="Text.xml" path="doc/Style/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData FontStyle(FontStyle style)
        {
            data.FontStyle = style;
            return data;
        }

        /// <include file="Text.xml" path="doc/Align/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Align(TextAnchor anchor)
        {
            data.Align = anchor;
            return data;
        }

        /// <include file="Text.xml" path="doc/Center/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Center() => data.Align(TextAnchor.MiddleCenter);

        /// <include file="Text.xml" path="doc/Wrap/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Wrap(WhiteSpace whiteSpace)
        {
            data.Wrap = whiteSpace;
            return data;
        }

        /// <include file="Text.xml" path="doc/Overflow/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Overflow(TextOverflow overflow)
        {
            data.Overflow = overflow;
            return data;
        }

        /// <include file="Text.xml" path="doc/FontSize/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData FontSize(Length size)
        {
            data.FontSize = size;
            return data;
        }

        /// <include file="Text.xml" path="doc/LetterSpacing/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData LetterSpacing(Length spacing)
        {
            data.LetterSpacing = spacing;
            return data;
        }

        /// <include file="Text.xml" path="doc/WordSpacing/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData WordSpacing(Length spacing)
        {
            data.WordSpacing = spacing;
            return data;
        }

        /// <include file="Text.xml" path="doc/ParagraphSpacing/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData ParagraphSpacing(Length spacing)
        {
            data.ParagraphSpacing = spacing;
            return data;
        }

        /// <include file="Text.xml" path="doc/Color/HTML/*" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Color(string htmlString)
        {
            if (ColorUtility.TryParseHtmlString(htmlString, out Color color))
            {
                data.Color = color;
            }

            return data;
        }

        /// <include file="Text.xml" path="doc/Color/summary" />
        /// <include file="Text.xml" path="doc/Color/param" />
        /// <include file="Text.xml" path="doc/returns" />
        public TextData Color(Color color)
        {
            data.Color = color;
            return data;
        }

        /// <include file="Text.xml" path="doc/OutlineWidth/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData OutlineWidth(float width)
        {
            data.OutlineWidth = width;
            return data;
        }

        /// <include file="Text.xml" path="doc/OutlineColor/HTML/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/OutlineColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData OutlineColor(string htmlString)
        {
            if (ColorUtility.TryParseHtmlString(htmlString, out Color color))
            {
                data.Color = color;
            }

            return data;
        }

        /// <include file="Text.xml" path="doc/OutlineColor/summary" />
        /// <include file="Text.xml" path="doc/OutlineColor/param" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/OutlineColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData OutlineColor(Color color)
        {
            data.OutlineColor = color;
            return data;
        }

        /// <include file="Text.xml" path="doc/Shadow/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData Shadow(TextShadow shadow)
        {
            data.TextShadow = shadow;
            return data;
        }

        /// <include file="Text.xml" path="doc/ShadowParams/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData Shadow(Color color, Vector2 offsetVector, float blurRadius) => data.Shadow(
            new TextShadow
            {
                offset = offsetVector,
                color = color,
                blurRadius = blurRadius,
            });

        /// <include file="Text.xml" path="doc/ShadowColor/HTML/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/ShadowColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowColor(string htmlString)
        {
            if (ColorUtility.TryParseHtmlString(htmlString, out Color color))
            {
                data.TextShadow = data.TextShadow.value with { color = color };
            }

            return data;
        }

        /// <include file="Text.xml" path="doc/ShadowColor/summary" />
        /// <include file="Text.xml" path="doc/ShadowColor/param" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/ShadowColor/remarks" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowColor(Color color)
        {
            data.TextShadow = data.TextShadow.value with { color = color };
            return data;
        }

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowParams/param[@name='offsetVector']" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowOffset(Vector2 offsetVector)
        {
            data.TextShadow = data.TextShadow.value with { offset = offsetVector };
            return data;
        }

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offset']" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowOffset(float offset) => data.ShadowOffset(new Vector2(offset, offset));

        /// <include file="Text.xml" path="doc/ShadowOffset/summary" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offsetX']" />
        /// <include file="Text.xml" path="doc/ShadowOffset/param[@name='offsetY']" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowOffset(float offsetX, float offsetY) => data.ShadowOffset(new Vector2(offsetX, offsetY));

        /// <include file="Text.xml" path="doc/ShadowBlur/*" />
        /// <include file="Text.xml" path="doc/returns" />
        /// <include file="Text.xml" path="doc/seealso" />
        public TextData ShadowBlur(float radius)
        {
            data.TextShadow = data.TextShadow.value with { blurRadius = radius };
            return data;
        }
    }
}
