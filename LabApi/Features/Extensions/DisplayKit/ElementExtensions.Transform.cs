using DisplayKit.Interfaces;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1601
#pragma warning disable SA1629

public static partial class ElementExtensions
{
    extension<T>(T element)
        where T : IDisplayElement
    {
        /// <include file="Transform.xml" path="doc/Translate/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T Translate(Length x, Length y)
        {
            element.Transform.Translate(x, y);
            return element;
        }

        /// <include file="Transform.xml" path="doc/TranslateX/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param[@name='x']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/TranslateX/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T TranslateX(Length x)
        {
            element.Transform.TranslateX(x);
            return element;
        }

        /// <include file="Transform.xml" path="doc/TranslateY/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param[@name='y']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/TranslateY/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T TranslateY(Length y)
        {
            element.Transform.TranslateY(y);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='scale']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T Scale(Vector3 scale)
        {
            element.Transform.Scale(scale);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='scalar']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T Scale(float scalar)
        {
            element.Transform.Scale(scalar);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='y']" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='z']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T Scale(float x, float y, float z = 1)
        {
            element.Transform.Scale(x, y, z);
            return element;
        }

        /// <include file="Transform.xml" path="doc/ScaleX/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='x']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/ScaleX/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T ScaleX(float x)
        {
            element.Transform.ScaleX(x);
            return element;
        }

        /// <include file="Transform.xml" path="doc/ScaleY/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='y']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/ScaleY/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T ScaleY(float y)
        {
            element.Transform.ScaleY(y);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Rotate/*" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T Rotate(Angle angle)
        {
            element.Transform.Rotate(angle);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Origin/summary" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='origin']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T WithTransformOrigin(TransformOrigin origin)
        {
            element.Transform.Origin(origin);
            return element;
        }

        /// <include file="Transform.xml" path="doc/Origin/summary" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='y']" />
        /// <include file="Element.xml" path="returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public T WithTransformOrigin(Length x, Length y)
        {
            element.Transform.Origin(x, y);
            return element;
        }
    }
}
