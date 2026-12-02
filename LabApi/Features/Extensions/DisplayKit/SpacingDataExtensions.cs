using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="SpacingData"/> class.
/// </summary>
public static class SpacingDataExtensions
{
    extension(SpacingData data)
    {
        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='uniform']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Margin(Length uniform)
        {
            data.MarginTop = uniform;
            data.MarginRight = uniform;
            data.MarginBottom = uniform;
            data.MarginLeft = uniform;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='topAndBottom']"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Margin(Length topAndBottom, Length leftAndRight)
        {
            data.MarginTop = data.MarginBottom = topAndBottom;
            data.MarginLeft = data.MarginRight = leftAndRight;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/Margin/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Margin(Length top, Length leftAndRight, Length bottom)
        {
            data.MarginTop = top;
            data.MarginLeft = data.MarginRight = leftAndRight;
            data.MarginBottom = bottom;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Right/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Left/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Margin(Length top, Length right, Length bottom, Length left)
        {
            data.MarginTop = top;
            data.MarginRight = right;
            data.MarginBottom = bottom;
            data.MarginLeft = left;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='uniform']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Padding(Length uniform)
        {
            data.PaddingTop = uniform;
            data.PaddingRight = uniform;
            data.PaddingBottom = uniform;
            data.PaddingLeft = uniform;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='topAndBottom']"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Padding(Length topAndBottom, Length leftAndRight)
        {
            data.PaddingTop = data.PaddingBottom = topAndBottom;
            data.PaddingLeft = data.PaddingRight = leftAndRight;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/Padding/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Padding(Length top, Length leftAndRight, Length bottom)
        {
            data.PaddingTop = top;
            data.PaddingLeft = data.PaddingRight = leftAndRight;
            data.PaddingBottom = bottom;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Right/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Left/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData Padding(Length top, Length right, Length bottom, Length left)
        {
            data.PaddingTop = top;
            data.PaddingRight = right;
            data.PaddingBottom = bottom;
            data.PaddingLeft = left;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Top/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData MarginTop(Length top)
        {
            data.MarginTop = top;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Right/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData MarginRight(Length right)
        {
            data.MarginRight = right;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Bottom/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData MarginBottom(Length bottom)
        {
            data.MarginBottom = bottom;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Left/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData MarginLeft(Length left)
        {
            data.MarginLeft = left;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Top/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData PaddingTop(Length top)
        {
            data.PaddingTop = top;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Right/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData PaddingRight(Length right)
        {
            data.PaddingRight = right;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Bottom/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData PaddingBottom(Length bottom)
        {
            data.PaddingBottom = bottom;
            return data;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Left/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Spacing.xml" path="doc/returns"/>
        public SpacingData PaddingLeft(Length left)
        {
            data.PaddingLeft = left;
            return data;
        }
    }
}
