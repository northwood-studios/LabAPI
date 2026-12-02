using DisplayKit.Interfaces;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for <see cref="IDisplayElement"/>s.
/// </summary>
public static partial class ElementExtensions
{
    extension<T>(T element)
        where T : IDisplayElement
    {
        /// <summary>
        /// Sets the background color of the element.
        /// </summary>
        /// <param name="color">Background color to paint in the element's box.</param>
        /// <include file="Element.xml" path="returns"/>
        public T WithBackground(Color color)
        {
            element.Background.Color = color;
            return element;
        }

        /// <summary>
        /// Sets the background color of the element if the provided color is valid.
        /// </summary>
        /// <param name="htmlString">The <see href="https://docs.unity3d.com/ScriptReference/ColorUtility.TryParseHtmlString.html">HTML representation</see> of the background color to set.</param>
        /// <include file="Element.xml" path="returns"/>
        public T WithBackground(string htmlString)
        {
            if (ColorUtility.TryParseHtmlString(htmlString, out Color color))
            {
                element.Background.Color = color;
            }

            return element;
        }

        /// <summary>
        /// Makes the element absolutely positioned, places it 50% from the top and left, and translates it back by 50% of the element's size on both axes.
        /// This results in the element being positioned in the center of the parent.
        /// Useful if the element needs to be placed above others.
        /// </summary>
        /// <include file="Element.xml" path="returns"/>
        public T PositionAbsoluteCenter() => element.PositionAbsolute()
            .PlaceTopLeft(Length.Percent(50), Length.Percent(50))
            .Translate(Length.Percent(-50), Length.Percent(-50));
    }
}
