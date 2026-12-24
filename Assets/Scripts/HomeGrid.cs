using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
[AddComponentMenu("UI/Home Grid")]
public sealed class HomeGrid : MaskableGraphic {
    [Min(16)] public float spacing = 64;
    [Min(0)] public float thickness = 1.5f;

    protected override void OnPopulateMesh(VertexHelper mesh) {
        mesh.Clear();
        var r = rectTransform.rect;
        float step = Mathf.Max(16, spacing);
        for (float x = r.center.x - Mathf.Floor(r.width / (2 * step)) * step; x < r.xMax; x += step)
            Quad(mesh, x, r.yMin, x + thickness, r.yMax);
        for (float y = r.center.y - Mathf.Floor(r.height / (2 * step)) * step; y < r.yMax; y += step)
            Quad(mesh, r.xMin, y, r.xMax, y + thickness);
    }

    private void Quad(VertexHelper mesh, float x, float y, float right, float top) {
        int start = mesh.currentVertCount;
        mesh.AddVert(new Vector3(x, y), color, Vector2.zero);
        mesh.AddVert(new Vector3(x, top), color, Vector2.zero);
        mesh.AddVert(new Vector3(right, top), color, Vector2.zero);
        mesh.AddVert(new Vector3(right, y), color, Vector2.zero);
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
