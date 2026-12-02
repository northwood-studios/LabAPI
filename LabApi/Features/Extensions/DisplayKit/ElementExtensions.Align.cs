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
        /// <include file="Align.xml" path="doc/CenterChildren/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <seealso cref="JustifyContent"/>
        /// <seealso cref="AlignItems"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        /// <include file="Align.xml" path="doc/CenterChildren/seealso"/>
        public T CenterChildren()
        {
            element.Align.CenterChildren();
            return element;
        }

        /// <include file="Align.xml" path="doc/Justify/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T JustifyContent(Justify justify)
        {
            element.Align.JustifyContent = justify;
            return element;
        }

        /// <summary>Calls <see cref="JustifyContent"/> with <see cref="Justify.Center"/>, centering children on the main axis of this container.</summary>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        /// <include file="Align.xml" path="doc/Justify/seealso"/>
        public T JustifyContentCenter()
            => element.JustifyContent(Justify.Center);

        /// <include file="Align.xml" path="doc/AlignItems/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T AlignItems(Align align)
        {
            element.Align.AlignItems = align;
            return element;
        }

        /// <summary>Calls <see cref="AlignItems"/> with <see cref="Align.Center"/>, centering children on the cross axis of this container.</summary>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        /// <include file="Align.xml" path="doc/AlignItems/seealso"/>
        public T AlignItemsCenter()
            => element.AlignItems(Align.Center);

        /// <include file="Align.xml" path="doc/AlignContent/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T AlignContent(Align align)
        {
            element.Align.AlignContent = align;
            return element;
        }

        /// <include file="Align.xml" path="doc/AlignSelf/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T AlignSelf(Align align)
        {
            element.Align.AlignSelf = align;
            return element;
        }
    }
}
