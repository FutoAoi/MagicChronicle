using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class MapRouteDashes : BaseMeshEffect
{
    private const float DashSpacing = 24f;
    private const float DashLength = 12f;

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive())
            return;

        Rect rect = graphic.rectTransform.rect;
        int count = Mathf.Max(1, Mathf.RoundToInt(rect.height / DashSpacing));
        float spacing = rect.height / count;
        float halfLength = Mathf.Min(DashLength, spacing * 0.5f) * 0.5f;
        float halfWidth = rect.width * 0.36f;
        Color32 color = graphic.color;

        vertices.Clear();
        for (int i = 0; i < count; i++)
        {
            float center = rect.yMin + (i + 0.5f) * spacing;
            int first = vertices.currentVertCount;
            vertices.AddVert(new Vector3(-halfWidth, center - halfLength), color, Vector2.zero);
            vertices.AddVert(new Vector3(-halfWidth, center + halfLength), color, Vector2.zero);
            vertices.AddVert(new Vector3(halfWidth, center + halfLength), color, Vector2.zero);
            vertices.AddVert(new Vector3(halfWidth, center - halfLength), color, Vector2.zero);
            vertices.AddTriangle(first, first + 1, first + 2);
            vertices.AddTriangle(first + 2, first + 3, first);
        }
    }
}
