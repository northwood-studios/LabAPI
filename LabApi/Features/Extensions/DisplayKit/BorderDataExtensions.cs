using DisplayKit.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="BorderData"/> class.
/// </summary>
public static class BorderDataExtensions
{
    extension(BorderData data)
    {
        /// <include file="Border.xml" path="doc/Color/HTML/*" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public BorderData Color(string htmlString)
        {
            if (ColorUtility.TryParseHtmlString(htmlString, out Color color))
            {
                data.Color = color;
            }

            return data;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='uniformColor']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public BorderData Color(Color uniformColor)
        {
            data.Color = uniformColor;
            return data;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='topAndBottom']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public BorderData Color(Color topAndBottom, Color leftAndRight)
        {
            data.TopColor = data.BottomColor = topAndBottom;
            data.LeftColor = data.RightColor = leftAndRight;
            return data;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public BorderData Color(Color top, Color leftAndRight, Color bottom)
        {
            data.TopColor = top;
            data.LeftColor = data.RightColor = leftAndRight;
            data.BottomColor = bottom;
            return data;
        }

        /// <include file="Border.xml" path="doc/Color/summary" />
        /// <include file="Border.xml" path="doc/Color/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='right']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/Color/param[@name='left']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Color/seealso" />
        public BorderData Color(Color top, Color right, Color bottom, Color left)
        {
            data.TopColor = top;
            data.RightColor = right;
            data.BottomColor = bottom;
            data.LeftColor = left;
            return data;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='uniformWidth']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public BorderData Width(float uniformWidth)
        {
            data.Width = uniformWidth;
            return data;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='topAndBottom']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public BorderData Width(float topAndBottom, float leftAndRight)
        {
            data.TopWidth = data.BottomWidth = topAndBottom;
            data.LeftWidth = data.RightWidth = leftAndRight;
            return data;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='leftAndRight']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public BorderData Width(float top, float leftAndRight, float bottom)
        {
            data.TopWidth = top;
            data.LeftWidth = data.RightWidth = leftAndRight;
            data.BottomWidth = bottom;
            return data;
        }

        /// <include file="Border.xml" path="doc/Width/summary" />
        /// <include file="Border.xml" path="doc/Width/param[@name='top']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='right']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='bottom']" />
        /// <include file="Border.xml" path="doc/Width/param[@name='left']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Width/seealso" />
        public BorderData Width(float top, float right, float bottom, float left)
        {
            data.TopWidth = top;
            data.RightWidth = right;
            data.BottomWidth = bottom;
            data.LeftWidth = left;
            return data;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='uniform']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public BorderData Radius(Length uniform)
        {
            data.Radius = uniform;
            return data;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeftAndBottomRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRightAndBottomLeft']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public BorderData Radius(Length topLeftAndBottomRight, Length topRightAndBottomLeft)
        {
            data.TopLeftRadius = data.BottomRightRadius = topLeftAndBottomRight;
            data.TopRightRadius = data.BottomLeftRadius = topRightAndBottomLeft;
            return data;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRightAndBottomLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomRight']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public BorderData Radius(Length topLeft, Length topRightAndBottomLeft, Length bottomRight)
        {
            data.TopLeftRadius = topLeft;
            data.TopRightRadius = data.BottomLeftRadius = topRightAndBottomLeft;
            data.BottomRightRadius = bottomRight;
            return data;
        }

        /// <include file="Border.xml" path="doc/Radius/summary" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topLeft']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='topRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomRight']" />
        /// <include file="Border.xml" path="doc/Radius/param[@name='bottomLeft']" />
        /// <include file="Border.xml" path="doc/returns" />
        /// <include file="Border.xml" path="doc/Radius/seealso" />
        public BorderData Radius(Length topLeft, Length topRight, Length bottomRight, Length bottomLeft)
        {
            data.TopLeftRadius = topLeft;
            data.TopRightRadius = topRight;
            data.BottomRightRadius = bottomRight;
            data.BottomLeftRadius = bottomLeft;
            return data;
        }

        /// <include file="Border.xml" path="doc/Top/*" />
        /// <include file="Border.xml" path="doc/returns" />
        public BorderData Top(float width, Color color)
        {
            data.TopWidth = width;
            data.TopColor = color;
            return data;
        }

        /// <include file="Border.xml" path="doc/Right/*" />
        /// <include file="Border.xml" path="doc/returns" />
        public BorderData Right(float width, Color color)
        {
            data.RightWidth = width;
            data.RightColor = color;
            return data;
        }

        /// <include file="Border.xml" path="doc/Bottom/*" />
        /// <include file="Border.xml" path="doc/returns" />
        public BorderData Bottom(float width, Color color)
        {
            data.BottomWidth = width;
            data.BottomColor = color;
            return data;
        }

        /// <include file="Border.xml" path="doc/Left/*" />
        /// <include file="Border.xml" path="doc/returns" />
        public BorderData Left(float width, Color color)
        {
            data.LeftWidth = width;
            data.LeftColor = color;
            return data;
        }
    }
}
