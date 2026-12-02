using DisplayKit.Data;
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
        /// <include file="Display.xml" path="doc/Opacity/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithOpacity(float opacity)
        {
            element.Display.Opacity = opacity;
            return element;
        }

        /// <include file="Display.xml" path="doc/Display/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithDisplayStyle(DisplayStyle display)
        {
            element.Display.Display = display;
            return element;
        }

        /// <include file="Display.xml" path="doc/Display/summary"/>
        /// <param name="flex">Whether to include the element in the layout.</param>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithDisplayStyle(bool flex)
            => element.WithDisplayStyle(flex ? DisplayStyle.Flex : DisplayStyle.None);

        /// <include file="Display.xml" path="doc/Flex/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T IncludeInLayout()
            => element.WithDisplayStyle(DisplayStyle.Flex);

        /// <include file="Display.xml" path="doc/None/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T ExcludeFromLayout()
            => element.WithDisplayStyle(DisplayStyle.None);

        /// <include file="Display.xml" path="doc/Visibility/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithVisibility(Visibility visibility)
        {
            element.Display.Visibility = visibility;
            return element;
        }

        /// <include file="Display.xml" path="doc/Visibility/summary"/>
        /// <param name="visible">Whether the element should be visible (if it's a <see cref="DisplayStyle.Flex"/> container).</param>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithVisibility(bool visible)
            => element.WithVisibility(visible ? Visibility.Visible : Visibility.Hidden);

        /// <include file="Display.xml" path="doc/Overflow/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T WithOverflow(Overflow overflow)
        {
            element.Display.Overflow = overflow;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="DisplayData.Overflow"/> property to <see cref="Overflow.Hidden"/>.
        /// </summary>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T HideOverflow()
            => element.WithOverflow(Overflow.Hidden);

        /// <include file="Display.xml" path="doc/Show/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T Show()
            => element.WithVisibility(Visibility.Visible);

        /// <include file="Display.xml" path="doc/Hide/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Display.xml" path="doc/seealso"/>
        public T Hide()
            => element.WithVisibility(Visibility.Hidden);
    }
}
