using DisplayKit.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace LabApi.Features.Extensions.DisplayKit;

#pragma warning disable SA1629

/// <summary>
/// Extensions for the <see cref="global::DisplayKit.Data.TransformData"/> class.
/// </summary>
public static class TransformDataExtensions
{
    extension(TransformData data)
    {
        /// <include file="Transform.xml" path="doc/Translate/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Translate(Length x, Length y)
        {
            data.Translate = new Translate(x, y);
            return data;
        }

        /// <include file="Transform.xml" path="doc/TranslateX/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/TranslateX/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData TranslateX(Length x)
        {
            data.Translate = data.Translate.value with { x = x };
            return data;
        }

        /// <include file="Transform.xml" path="doc/TranslateY/summary" />
        /// <include file="Transform.xml" path="doc/Translate/param[@name='y']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/TranslateY/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData TranslateY(Length y)
        {
            data.Translate = data.Translate.value with { y = y };
            return data;
        }

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='scale']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Scale(Vector3 scale)
        {
            data.Scale = new Scale(scale);
            return data;
        }

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='scalar']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Scale(float scalar) => data.Scale(new Vector3(scalar, scalar, scalar));

        /// <include file="Transform.xml" path="doc/Scale/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='y']" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='z']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Scale(float x, float y, float z = 1) => data.Scale(new Vector3(x, y, z));

        /// <include file="Transform.xml" path="doc/ScaleX/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/ScaleX/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData ScaleX(float x)
        {
            Vector3 scale = data.Scale.value.value;
            return data.Scale(x, scale.y, scale.z);
        }

        /// <include file="Transform.xml" path="doc/ScaleY/summary" />
        /// <include file="Transform.xml" path="doc/Scale/param[@name='y']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/ScaleY/remarks" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData ScaleY(float y)
        {
            Vector3 scale = data.Scale.value.value;
            return data.Scale(scale.x, y, scale.z);
        }

        /// <include file="Transform.xml" path="doc/Rotate/*" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Rotate(Angle angle)
        {
            data.Rotate = new UnityEngine.UIElements.Rotate(angle);
            return data;
        }

        /// <include file="Transform.xml" path="doc/Origin/summary" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='origin']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Origin(TransformOrigin origin)
        {
            data.TransformOrigin = origin;
            return data;
        }

        /// <include file="Transform.xml" path="doc/Origin/summary" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='x']" />
        /// <include file="Transform.xml" path="doc/Origin/param[@name='y']" />
        /// <include file="Transform.xml" path="doc/returns" />
        /// <include file="Transform.xml" path="doc/seealso" />
        public TransformData Origin(Length x, Length y) => data.Origin(new TransformOrigin(x, y, 0));
    }
}
