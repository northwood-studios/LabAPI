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
        /// <include file="Flex.xml" path="doc/Basis/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T WithFlexBasis(Length basis)
        {
            element.Flex.Basis = basis;
            return element;
        }

        /// <include file="Flex.xml" path="doc/Shrink/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T WithFlexShrink(float shrink)
        {
            element.Flex.Shrink = shrink;
            return element;
        }

        /// <include file="Flex.xml" path="doc/Grow/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T WithFlexGrow(float grow)
        {
            element.Flex.Grow = grow;
            return element;
        }

        /// <include file="Flex.xml" path="doc/Direction/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T WithFlexDirection(FlexDirection direction)
        {
            element.Flex.Direction = direction;
            return element;
        }

        /// <include file="Flex.xml" path="doc/Row/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T FlexRow()
        {
            element.Flex.Row();
            return element;
        }

        /// <include file="Flex.xml" path="doc/RowReverse/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T FlexRowReverse()
        {
            element.Flex.RowReverse();
            return element;
        }

        /// <include file="Flex.xml" path="doc/Column/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T FlexColumn()
        {
            element.Flex.Column();
            return element;
        }

        /// <include file="Flex.xml" path="doc/ColumnReverse/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T FlexColumnReverse()
        {
            element.Flex.ColumnReverse();
            return element;
        }

        /// <include file="Flex.xml" path="doc/Wrap/*"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T WithFlexWrap(Wrap wrap = Wrap.Wrap)
        {
            element.Flex.Wrap = wrap;
            return element;
        }

        /// <include file="Flex.xml" path="doc/FillContainer/summary"/>
        /// <include file="Element.xml" path="returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public T FillContainer()
        {
            element.Flex.FillContainer();
            return element;
        }
    }
}
