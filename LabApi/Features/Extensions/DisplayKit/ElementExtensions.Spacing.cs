using DisplayKit.Interfaces;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1601
#pragma warning disable SA1629

public static partial class ElementExtensions
{
    extension<T>(T element)
        where T : IDisplayElement
    {
        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='uniform']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMargin(Length uniform)
        {
            element.Spacing.Margin(uniform);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='topAndBottom']"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMargin(Length topAndBottom, Length leftAndRight)
        {
            element.Spacing.Margin(topAndBottom, leftAndRight);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/Margin/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMargin(Length top, Length leftAndRight, Length bottom)
        {
            element.Spacing.Margin(top, leftAndRight, bottom);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/summary"/>
        /// <include file="Spacing.xml" path="doc/Margin/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Right/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/Margin/Left/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMargin(Length top, Length right, Length bottom, Length left)
        {
            element.Spacing.Margin(top, right, bottom, left);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='uniform']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPadding(Length uniform)
        {
            element.Spacing.Padding(uniform);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='topAndBottom']"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPadding(Length topAndBottom, Length leftAndRight)
        {
            element.Spacing.Padding(topAndBottom, leftAndRight);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/param[@name='leftAndRight']"/>
        /// <include file="Spacing.xml" path="doc/Padding/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPadding(Length top, Length leftAndRight, Length bottom)
        {
            element.Spacing.Padding(top, leftAndRight, bottom);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/summary"/>
        /// <include file="Spacing.xml" path="doc/Padding/Top/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Right/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Bottom/param"/>
        /// <include file="Spacing.xml" path="doc/Padding/Left/param"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPadding(Length top, Length right, Length bottom, Length left)
        {
            element.Spacing.Padding(top, right, bottom, left);
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Top/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMarginTop(Length top)
        {
            element.Spacing.MarginTop = top;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Right/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMarginRight(Length right)
        {
            element.Spacing.MarginRight = right;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Bottom/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMarginBottom(Length bottom)
        {
            element.Spacing.MarginBottom = bottom;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Margin/Left/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithMarginLeft(Length left)
        {
            element.Spacing.MarginLeft = left;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Top/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPaddingTop(Length top)
        {
            element.Spacing.PaddingTop = top;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Right/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPaddingRight(Length right)
        {
            element.Spacing.PaddingRight = right;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Bottom/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPaddingBottom(Length bottom)
        {
            element.Spacing.PaddingBottom = bottom;
            return element;
        }

        /// <include file="Spacing.xml" path="doc/Padding/Left/*"/>
        /// <include file="Spacing.xml" path="doc/seealso"/>
        /// <include file="Element.xml" path="returns"/>
        public T WithPaddingLeft(Length left)
        {
            element.Spacing.PaddingLeft = left;
            return element;
        }
    }
}
