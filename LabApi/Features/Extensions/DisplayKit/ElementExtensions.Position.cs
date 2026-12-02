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
        /// <include file="Position.xml" path="doc/Absolute/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PositionAbsolute()
        {
            element.Position.Absolute();
            return element;
        }

        /// <include file="Position.xml" path="doc/Relative/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PositionRelative()
        {
            element.Position.Relative();
            return element;
        }

        /// <include file="Position.xml" path="doc/Top/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithTop(Length top)
        {
            element.Position.Top = top;
            return element;
        }

        /// <include file="Position.xml" path="doc/Right/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithRight(Length right)
        {
            element.Position.Right = right;
            return element;
        }

        /// <include file="Position.xml" path="doc/Bottom/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithBottom(Length bottom)
        {
            element.Position.Bottom = bottom;
            return element;
        }

        /// <include file="Position.xml" path="doc/Left/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T WithLeft(Length left)
        {
            element.Position.Left = left;
            return element;
        }

        /// <include file="Position.xml" path="doc/TopLeft/*" />
        /// <include file="Position.xml" path="doc/Top/param" />
        /// <include file="Position.xml" path="doc/Left/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PlaceTopLeft(Length top, Length left)
        {
            element.Position.TopLeft(top, left);
            return element;
        }

        /// <include file="Position.xml" path="doc/TopRight/*" />
        /// <include file="Position.xml" path="doc/Top/param" />
        /// <include file="Position.xml" path="doc/Right/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PlaceTopRight(Length top, Length right)
        {
            element.Position.TopRight(top, right);
            return element;
        }

        /// <include file="Position.xml" path="doc/BottomRight/*" />
        /// <include file="Position.xml" path="doc/Bottom/param" />
        /// <include file="Position.xml" path="doc/Right/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PlaceBottomRight(Length bottom, Length right)
        {
            element.Position.BottomRight(bottom, right);
            return element;
        }

        /// <include file="Position.xml" path="doc/BottomLeft/*" />
        /// <include file="Position.xml" path="doc/Bottom/param" />
        /// <include file="Position.xml" path="doc/Left/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Element.xml" path="returns" />
        public T PlaceBottomLeft(Length bottom, Length left)
        {
            element.Position.BottomLeft(bottom, left);
            return element;
        }
    }
}
