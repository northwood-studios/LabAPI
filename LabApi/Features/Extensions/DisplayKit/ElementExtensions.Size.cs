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
        /// <include file="Size.xml" path="doc/Width/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithWidth(Length width)
        {
            element.Size.Width = width;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="SizeData.Width"/> property to a percentage based on a scalar (0-1).
        /// </summary>
        /// <param name="ratio">The width ratio relative to the parent's width. 0 = 0%, 1 = 100%.</param>
        /// <include file="Element.xml" path="returns" />
        /// <remarks>The value is not clamped.</remarks>
        /// <include file="Size.xml" path="doc/seealso" />
        public T WithWidthRatio(float ratio)
            => element.WithWidth(Length.Percent(ratio * 100));

        /// <include file="Size.xml" path="doc/Height/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithHeight(Length height)
        {
            element.Size.Height = height;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="SizeData.Height"/> property to a percentage based on a scalar (0-1).
        /// </summary>
        /// <param name="ratio">The height ratio relative to the parent's height. 0 = 0%, 1 = 100%.</param>
        /// <include file="Element.xml" path="returns" />
        /// <remarks>The value is not clamped.</remarks>
        /// <include file="Size.xml" path="doc/seealso" />
        public T WithHeightRatio(float ratio)
            => element.WithHeight(Length.Percent(ratio * 100));

        /// <summary>
        /// Sets the <see cref="SizeData.Width"/> and <see cref="SizeData.Height"/> properties.
        /// </summary>
        /// <include file="Size.xml" path="doc/Width/param" />
        /// <include file="Size.xml" path="doc/Height/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithSize(Length width, Length height)
        {
            element.Size.Width = width;
            element.Size.Height = height;
            return element;
        }

        /// <include file="Size.xml" path="doc/MinWidth/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithMinWidth(Length minWidth)
        {
            element.Size.MinWidth = minWidth;
            return element;
        }

        /// <include file="Size.xml" path="doc/MaxWidth/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithMaxWidth(Length maxWidth)
        {
            element.Size.MaxWidth = maxWidth;
            return element;
        }

        /// <include file="Size.xml" path="doc/MinHeight/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithMinHeight(Length minHeight)
        {
            element.Size.MinHeight = minHeight;
            return element;
        }

        /// <include file="Size.xml" path="doc/MaxHeight/*" />
        /// <include file="Size.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithMaxHeight(Length maxHeight)
        {
            element.Size.MaxHeight = maxHeight;
            return element;
        }

        /// <summary>
        /// Sets the <see cref="SizeData.MinWidth"/> and <see cref="SizeData.MaxWidth"/> properties.
        /// </summary>
        /// <include file="Size.xml" path="doc/MinWidth/param" />
        /// <include file="Size.xml" path="doc/MaxWidth/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithWidthConstraints(Length minWidth, Length maxWidth)
            => element.WithMinWidth(minWidth).WithMaxWidth(maxWidth);

        /// <summary>
        /// Sets the <see cref="SizeData.MinHeight"/> and <see cref="SizeData.MaxHeight"/> properties.
        /// </summary>
        /// <include file="Size.xml" path="doc/MinHeight/param" />
        /// <include file="Size.xml" path="doc/MaxHeight/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithHeightConstraints(Length minHeight, Length maxHeight)
            => element.WithMinHeight(minHeight).WithMaxHeight(maxHeight);

        /// <summary>
        /// Sets the <see cref="SizeData.MinWidth"/>, <see cref="SizeData.MaxWidth"/>, <see cref="SizeData.MinHeight"/> and <see cref="SizeData.MaxHeight"/> properties.
        /// </summary>
        /// <include file="Size.xml" path="doc/MinWidth/param" />
        /// <include file="Size.xml" path="doc/MaxWidth/param" />
        /// <include file="Size.xml" path="doc/MinHeight/param" />
        /// <include file="Size.xml" path="doc/MaxHeight/param" />
        /// <include file="Element.xml" path="returns" />
        public T WithSizeConstraints(Length minWidth, Length maxWidth, Length minHeight, Length maxHeight)
            => element.WithWidthConstraints(minWidth, maxWidth).WithHeightConstraints(minHeight, maxHeight);
    }
}
