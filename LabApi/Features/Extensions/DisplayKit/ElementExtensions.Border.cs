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
        /// <include file="Border.xml" path="doc/Color/HTML/*" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public T WithBorderColor(string htmlString)
        {
            element.Border.Color(htmlString);
            return element;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='uniformColor']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public T WithBorderColor(Color uniformColor)
        {
            element.Border.Color(uniformColor);
            return element;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='topAndBottom']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='leftAndRight']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public T WithBorderColor(Color topAndBottom, Color leftAndRight)
        {
            element.Border.Color(topAndBottom, leftAndRight);
            return element;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='bottom']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public T WithBorderColor(Color top, Color leftAndRight, Color bottom)
        {
            element.Border.Color(top, leftAndRight, bottom);
            return element;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='right']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='left']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public T WithBorderColor(Color top, Color right, Color bottom, Color left)
        {
            element.Border.Color(top, right, bottom, left);
            return element;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='uniformWidth']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public T WithBorderWidth(float uniformWidth)
        {
            element.Border.Width(uniformWidth);
            return element;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='topAndBottom']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='leftAndRight']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public T WithBorderWidth(float topAndBottom, float leftAndRight)
        {
            element.Border.Width(topAndBottom, leftAndRight);
            return element;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='bottom']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public T WithBorderWidth(float top, float leftAndRight, float bottom)
        {
            element.Border.Width(top, leftAndRight, bottom);
            return element;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='right']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='left']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public T WithBorderWidth(float top, float right, float bottom, float left)
        {
            element.Border.Width(top, right, bottom, left);
            return element;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='uniform']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public T WithBorderRadius(Length uniform)
        {
            element.Border.Radius(uniform);
            return element;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeftAndBottomRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRightAndBottomLeft']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public T WithBorderRadius(Length topLeftAndBottomRight, Length topRightAndBottomLeft)
        {
            element.Border.Radius(topLeftAndBottomRight, topRightAndBottomLeft);
            return element;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRightAndBottomLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomRight']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public T WithBorderRadius(Length topLeft, Length topRightAndBottomLeft, Length bottomRight)
        {
            element.Border.Radius(topLeft, topRightAndBottomLeft, bottomRight);
            return element;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomLeft']" />
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public T WithBorderRadius(Length topLeft, Length topRight, Length bottomRight, Length bottomLeft)
        {
            element.Border.Radius(topLeft, topRight, bottomRight, bottomLeft);
            return element;
        }

        /// <summary>
        /// Sets the border width and color on all sides.
        /// </summary>
        /// <include file="Border.xml" path="doc/Width/param[@name='uniformWidth']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='uniformColor']" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorder(float uniformWidth, Color uniformColor)
            => element.WithBorderWidth(uniformWidth).WithBorderColor(uniformColor);

        /// <summary>
        /// Sets the border width on all sides, and the border color on all sides if the provided color is valid.
        /// </summary>
        /// <include file="Border.xml" path="doc/Width/param[@name='uniformWidth']" />
        /// <include file="Border.xml" path="doc/Color/HTML/param" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorder(float uniformWidth, string htmlString)
            => element.WithBorderWidth(uniformWidth).WithBorderColor(htmlString);

        /// <include file="Border.xml" path="doc/Top/*" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorderTop(float width, Color color)
        {
            element.Border.Top(width, color);
            return element;
        }

        /// <include file="Border.xml" path="doc/Right/*" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorderRight(float width, Color color)
        {
            element.Border.Right(width, color);
            return element;
        }

        /// <include file="Border.xml" path="doc/Bottom/*" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorderBottom(float width, Color color)
        {
            element.Border.Bottom(width, color);
            return element;
        }

        /// <include file="Border.xml" path="doc/Left/*" />
        /// <include file="Element.xml" path="returns"/>
        public T WithBorderLeft(float width, Color color)
        {
            element.Border.Left(width, color);
            return element;
        }
    }
}
