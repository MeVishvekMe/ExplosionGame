using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class HangarGraphic : MaskableGraphic {
    public enum Shape { Chevron, Play, Panel, Heading }
    public Shape shape;
    [Range(0, .45f)] public float cut = .18f;

    protected override void OnPopulateMesh(VertexHelper mesh) {
        mesh.Clear();
        Rect r = rectTransform.rect;
        void Point(float x, float y) {
            mesh.AddVert(new Vector3(r.xMin + x*r.width, r.yMin + y*r.height), color, Vector2.zero);
        }
        if (shape == Shape.Heading) {
            Point(.5f, 1); Point(1, 0); Point(.5f, .22f); Point(0, 0);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(0, 2, 3);
        } else if (shape == Shape.Chevron) {
            Point(0, 1); Point(.36f, 1); Point(1, .5f);
            Point(.36f, 0); Point(0, 0); Point(.64f, .5f);
            mesh.AddTriangle(0, 1, 5);
            mesh.AddTriangle(1, 2, 5);
            mesh.AddTriangle(5, 2, 3);
            mesh.AddTriangle(5, 3, 4);
        } else {
            float corner = cut * r.height / Mathf.Max(1, r.width);
            float skew = shape == Shape.Play ? corner * .6f : 0;
            Point(corner + skew, 1); Point(1 - corner, 1);
            Point(1, 1 - cut); Point(1 - skew, cut);
            Point(1 - corner - skew, 0); Point(corner, 0);
            Point(0, cut); Point(skew, 1 - cut);
            for (int i = 1; i < 7; i++) mesh.AddTriangle(0, i, i + 1);
        }
    }
}
