using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="FlexData"/> class.
/// </summary>
public static class FlexDataExtensions
{
    /// <param name="data">The data to modify.</param>
    extension(FlexData data)
    {
        /// <include file="Flex.xml" path="doc/Basis/*"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Basis(Length basis)
        {
            data.Basis = basis;
            return data;
        }

        /// <include file="Flex.xml" path="doc/Shrink/*"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Shrink(float shrink)
        {
            data.Shrink = shrink;
            return data;
        }

        /// <include file="Flex.xml" path="doc/Grow/*"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Grow(float grow)
        {
            data.Grow = grow;
            return data;
        }

        /// <include file="Flex.xml" path="doc/Direction/*"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Direction(FlexDirection direction)
        {
            data.Direction = direction;
            return data;
        }

        /// <include file="Flex.xml" path="doc/Row/summary"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Row() => data.Direction(FlexDirection.Row);

        /// <include file="Flex.xml" path="doc/RowReverse/summary"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData RowReverse() => data.Direction(FlexDirection.RowReverse);

        /// <include file="Flex.xml" path="doc/Column/summary"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Column() => data.Direction(FlexDirection.Column);

        /// <include file="Flex.xml" path="doc/ColumnReverse/summary"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData ColumnReverse() => data.Direction(FlexDirection.ColumnReverse);

        /// <include file="Flex.xml" path="doc/Wrap/*"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData Wrap(Wrap wrap)
        {
            data.Wrap = wrap;
            return data;
        }

        /// <include file="Flex.xml" path="doc/FillContainer/summary"/>
        /// <include file="Flex.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public FlexData FillContainer()
        {
            data.Shrink = 0;
            data.Grow = 1;
            return data;
        }
    }
}
