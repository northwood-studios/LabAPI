using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="SizeData"/> class.
/// </summary>
public static class SizeDataExtensions
{
    extension(SizeData data)
    {
        /// <include file="Size.xml" path="doc/Width/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData Width(Length width)
        {
            data.Width = width;
            return data;
        }

        /// <include file="Size.xml" path="doc/Height/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData Height(Length height)
        {
            data.Height = height;
            return data;
        }

        /// <include file="Size.xml" path="doc/MinWidth/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData MinWidth(Length minWidth)
        {
            data.MinWidth = minWidth;
            return data;
        }

        /// <include file="Size.xml" path="doc/MaxWidth/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData MaxWidth(Length maxWidth)
        {
            data.MaxWidth = maxWidth;
            return data;
        }

        /// <include file="Size.xml" path="doc/MinHeight/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData MinHeight(Length minHeight)
        {
            data.MinHeight = minHeight;
            return data;
        }

        /// <include file="Size.xml" path="doc/MaxHeight/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Size.xml" path="doc/returns" />
        public SizeData MaxHeight(Length maxHeight)
        {
            data.MaxHeight = maxHeight;
            return data;
        }
    }
}
