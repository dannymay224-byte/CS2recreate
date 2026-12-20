using UnityEngine;
using UnityEngine.Rendering;

namespace City.Runtime
{
    /// <summary>
    /// Напівпрозорий матеріал без освітлення для службової графіки: сітка, підсвітка клітинок.
    /// URP/Unlit за замовчуванням непрозорий, тому прозорість вмикається вручну.
    /// </summary>
    public static class OverlayMaterial
    {
        public static Material Create(Color color, string name)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");

            var m = new Material(shader) { name = name };

            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;

            m.SetColor("_BaseColor", color);
            m.SetColor("_Color", color);
            return m;
        }
    }
}
