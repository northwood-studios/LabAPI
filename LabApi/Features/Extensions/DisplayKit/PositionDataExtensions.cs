using DisplayKit.Data;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="PositionData"/> class.
/// </summary>
public static class PositionDataExtensions
{
    extension(PositionData data)
    {
        /// <include file="Position.xml" path="doc/Absolute/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Absolute()
        {
            data.Position = Position.Absolute;
            return data;
        }

        /// <include file="Position.xml" path="doc/Relative/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Relative()
        {
            data.Position = Position.Relative;
            return data;
        }

        /// <include file="Position.xml" path="doc/Top/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Top(Length top)
        {
            data.Top = top;
            return data;
        }

        /// <include file="Position.xml" path="doc/Right/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Right(Length right)
        {
            data.Right = right;
            return data;
        }

        /// <include file="Position.xml" path="doc/Bottom/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Bottom(Length bottom)
        {
            data.Bottom = bottom;
            return data;
        }

        /// <include file="Position.xml" path="doc/Left/*" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData Left(Length left)
        {
            data.Left = left;
            return data;
        }

        /// <include file="Position.xml" path="doc/TopLeft/*" />
        /// <include file="Position.xml" path="doc/Top/param" />
        /// <include file="Position.xml" path="doc/Left/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData TopLeft(Length top, Length left)
        {
            data.Top = top;
            data.Left = left;
            return data;
        }

        /// <include file="Position.xml" path="doc/TopRight/*" />
        /// <include file="Position.xml" path="doc/Top/param" />
        /// <include file="Position.xml" path="doc/Right/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData TopRight(Length top, Length right)
        {
            data.Top = top;
            data.Right = right;
            return data;
        }

        /// <include file="Position.xml" path="doc/BottomRight/*" />
        /// <include file="Position.xml" path="doc/Bottom/param" />
        /// <include file="Position.xml" path="doc/Right/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData BottomRight(Length bottom, Length right)
        {
            data.Bottom = bottom;
            data.Right = right;
            return data;
        }

        /// <include file="Position.xml" path="doc/BottomLeft/*" />
        /// <include file="Position.xml" path="doc/Bottom/param" />
        /// <include file="Position.xml" path="doc/Left/param" />
        /// <include file="Position.xml" path="doc/seealso" />
        /// <include file="Position.xml" path="doc/returns" />
        public PositionData BottomLeft(Length bottom, Length left)
        {
            data.Bottom = bottom;
            data.Left = left;
            return data;
        }
    }
}
