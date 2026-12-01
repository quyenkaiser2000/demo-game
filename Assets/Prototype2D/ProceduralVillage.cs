// PROTOTYPE - NOT FOR PRODUCTION
// Unity-generated geometry experiment: no imported image assets.
using UnityEngine;

public class ProceduralVillage : MonoBehaviour
{
    private Material material;
    private void Start()
    {
        material = new Material(Shader.Find("Sprites/Default"));
        Shape("Grass", new Vector2(0, 0), new Vector2(22, 12), new Color(0.31f, 0.48f, 0.27f), 0, 4);
        Shape("Plaza", Vector2.zero, new Vector2(10, 8), new Color(0.62f, 0.60f, 0.48f), 1, 4);
        Random.InitState(12);
        for (int y = -5; y <= 5; y++)
            for (int x = -6; x <= 6; x++)
            {
                float px = x * 0.72f + ((y & 1) == 0 ? 0 : 0.35f);
                float py = y * 0.65f;
                float shade = Random.Range(-0.05f, 0.05f);
                Shape("Paving stone", new Vector2(px, py), new Vector2(0.67f, 0.59f), new Color(0.71f + shade, 0.68f + shade, 0.57f + shade), 2, 8);
            }
        Tree(new Vector2(-5.5f, 1.6f), 1.1f);
        Tree(new Vector2(5.7f, 2.7f), 0.9f);
        Lantern(new Vector2(-2.8f, -2.7f));
        Lantern(new Vector2(2.8f, -2.7f));
        new GameObject("Falling blossoms").AddComponent<VillagePetals>();
    }

    private void Tree(Vector2 p, float size)
    {
        Shape("Tree shadow", p + new Vector2(0.15f, -1.1f) * size, new Vector2(2.7f, 0.7f) * size, new Color(0.14f, 0.22f, 0.12f, 0.4f), 3, 24);
        Shape("Trunk", p + new Vector2(0, -0.3f) * size, new Vector2(0.55f, 2.3f) * size, new Color(0.35f, 0.24f, 0.18f), 4, 8);
        for (int i = 0; i < 20; i++)
        {
            float angle = i * 2.4f;
            float radius = Mathf.Sqrt(i / 20f) * 1.7f;
            Vector2 at = p + new Vector2(Mathf.Cos(angle) * radius, 1.1f + Mathf.Sin(angle) * radius * 0.55f) * size;
            Color color = Color.Lerp(new Color(0.64f, 0.29f, 0.39f), new Color(1f, 0.70f, 0.74f), Random.value);
            Shape("Blossom canopy", at, new Vector2(1.25f, 0.9f) * size, color, 5 + i, 12);
        }
    }

    private void Lantern(Vector2 p)
    {
        Shape("Lantern shadow", p + Vector2.down * 0.35f, new Vector2(0.9f, 0.25f), new Color(0.2f, 0.2f, 0.15f, 0.4f), 30, 16);
        Shape("Lantern base", p + Vector2.down * 0.2f, new Vector2(0.38f, 0.45f), new Color(0.37f, 0.37f, 0.32f), 31, 4);
        Shape("Lantern light", p + Vector2.up * 0.15f, new Vector2(0.5f, 0.5f), new Color(1f, 0.72f, 0.28f), 32, 4);
        Shape("Lantern roof", p + Vector2.up * 0.46f, new Vector2(0.85f, 0.3f), new Color(0.29f, 0.37f, 0.41f), 33, 3);
    }

    private void Shape(string name, Vector2 position, Vector2 size, Color color, int order, int sides)
    {
        var go = new GameObject(name);
        go.transform.position = new Vector3(position.x, position.y, -order * 0.01f);
        var mesh = new Mesh();
        var vertices = new Vector3[sides + 1];
        var colors = new Color[vertices.Length];
        var triangles = new int[sides * 3];
        for (int i = 0; i <= sides; i++) colors[i] = color;
        for (int i = 0; i < sides; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2 / sides;
            vertices[i + 1] = new Vector3(Mathf.Cos(a) * size.x * 0.5f, Mathf.Sin(a) * size.y * 0.5f);
            triangles[i * 3] = 0; triangles[i * 3 + 1] = i + 1; triangles[i * 3 + 2] = (i + 1) % sides + 1;
        }
        mesh.vertices = vertices; mesh.triangles = triangles; mesh.colors = colors; mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().mesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.sortingOrder = order;
    }
}
