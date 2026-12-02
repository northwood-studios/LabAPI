using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="AlignData"/> class.
/// </summary>
public static class AlignDataExtensions
{
    /// <param name="data">The data to modify.</param>
    extension(AlignData data)
    {
        /// <include file="Align.xml" path="doc/CenterChildren/summary"/>
        /// <include file="Align.xml" path="doc/returns"/>
        /// <seealso cref="JustifyContent"/>
        /// <seealso cref="AlignItems"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        /// <include file="Align.xml" path="doc/CenterChildren/seealso"/>
        public AlignData CenterChildren()
        {
            data.JustifyContent = Justify.Center;
            data.AlignItems = Align.Center;
            return data;
        }

        /// <include file="Align.xml" path="doc/Justify/*"/>
        /// <include file="Align.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public AlignData JustifyContent(Justify justify)
        {
            data.JustifyContent = justify;
            return data;
        }

        /// <include file="Align.xml" path="doc/AlignItems/*"/>
        /// <include file="Align.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public AlignData AlignItems(Align align)
        {
            data.AlignItems = align;
            return data;
        }

        /// <include file="Align.xml" path="doc/AlignContent/*"/>
        /// <include file="Align.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public AlignData AlignContent(Align align)
        {
            data.AlignContent = align;
            return data;
        }

        /// <include file="Align.xml" path="doc/AlignSelf/*"/>
        /// <include file="Align.xml" path="doc/returns"/>
        /// <include file="Flex.xml" path="doc/seealso"/>
        public AlignData AlignSelf(Align align)
        {
            data.AlignSelf = align;
            return data;
        }
    }
}
