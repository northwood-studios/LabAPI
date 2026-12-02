using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="DisplayData"/> class.
/// </summary>
public static class DisplayDataExtensions
{
    /// <param name="data">The data to modify.</param>
    extension(DisplayData data)
    {
        /// <include file="Display.xml" path="doc/Opacity/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Opacity(float opacity)
        {
            data.Opacity = opacity;
            return data;
        }

        /// <include file="Display.xml" path="doc/Display/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Display(DisplayStyle display)
        {
            data.Display = display;
            return data;
        }

        /// <include file="Display.xml" path="doc/Flex/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Flex() => data.Display(DisplayStyle.Flex);

        /// <include file="Display.xml" path="doc/None/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData None() => data.Display(DisplayStyle.None);

        /// <include file="Display.xml" path="doc/Visibility/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Visibility(Visibility visibility)
        {
            data.Visibility = visibility;
            return data;
        }

        /// <include file="Display.xml" path="doc/Overflow/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Overflow(Overflow overflow)
        {
            data.Overflow = overflow;
            return data;
        }

        /// <include file="Display.xml" path="doc/Show/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Show()
            => data.Visibility(UnityEngine.UIElements.Visibility.Visible);

        /// <include file="Display.xml" path="doc/Hide/*"/>
        /// <include file="Display.xml" path="doc/returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public DisplayData Hide()
            => data.Visibility(UnityEngine.UIElements.Visibility.Hidden);
    }
}
