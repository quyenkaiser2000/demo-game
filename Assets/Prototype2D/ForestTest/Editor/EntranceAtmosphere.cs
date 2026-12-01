using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

internal static class EntranceAtmosphere
{
    private const string GeometryPath = "Assets/Prototype2D/ForestTest/OriginalAncientTree/AncientTreeGeometry.asset";
    private const string MeshPath = "Assets/Prototype2D/ForestTest/EntranceAtmosphere.asset";

    public static void Apply(Tilemap ground, Tilemap road, Transform forest)
    {
        // The road tiles include grass along the edges, so both layers share the same ambient tint.
        ground.color = ColorFromHex("A6B8D1");
        road.color = ground.color;
        foreach (Transform prop in forest)
        {
            if (!prop.name.StartsWith("Tree_", StringComparison.Ordinal)) continue;
            var art = prop.Find("Sprite")?.GetComponent<SpriteRenderer>();
            if (art == null) continue;
            // The far line cools off into the mist. Nearby trunks retain warmer midtones.
            float distance = Mathf.InverseLerp(-7f, 5f, prop.position.y);
            art.color = Color.Lerp(ColorFromHex("A8B4BD"), ColorFromHex("8D9BAE"), distance);
        }

        var pigments = AssetDatabase.LoadAssetAtPath<Material>(GeometryPath);
        if (pigments == null) throw new IOException("Pillar Pine pigments are missing.");
        var atmosphere = new GameObject("Entrance atmosphere");
        var names = new[] { "Sun on the forest floor", "Dappled sunlight", "Mist along the far bank", "Light through the canopy" };
        var order = new[] { -495, -494, 355, 360 };
        var renderers = new MeshRenderer[names.Length];
        var gradients = BuildGradients();
        var existing = AssetDatabase.LoadAllAssetsAtPath(MeshPath).OfType<Mesh>().ToDictionary(mesh => mesh.name);
        for (int index = 0; index < names.Length; index++)
        {
            var geometry = gradients[index].MakeMesh(names[index]);
            if (existing.TryGetValue(geometry.name, out var savedMesh))
            {
                EditorUtility.CopySerialized(geometry, savedMesh);
                UnityEngine.Object.DestroyImmediate(geometry);
                geometry = savedMesh;
                EditorUtility.SetDirty(geometry);
            }
            else if (index == 0 && existing.Count == 0)
            {
                AssetDatabase.CreateAsset(geometry, MeshPath);
            }
            else
            {
                AssetDatabase.AddObjectToAsset(geometry, MeshPath);
            }
            var layer = new GameObject(names[index]);
            layer.transform.SetParent(atmosphere.transform, false);
            layer.AddComponent<MeshFilter>().sharedMesh = geometry;
            var renderer = layer.AddComponent<MeshRenderer>();
            renderer.sortingOrder = order[index];
            renderer.sharedMaterial = pigments;
            renderers[index] = renderer;
        }

        atmosphere.AddComponent<EntranceBreeze>().SetLayers(renderers[1], renderers[2], renderers[3]);
    }

    private sealed class GradientMesh
    {
        public readonly List<Vector3> Vertices = new();
        public readonly List<Color> Colors = new();
        public readonly List<int> Indices = new();

        public Mesh MakeMesh(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(Vertices);
            mesh.SetColors(Colors);
            mesh.SetTriangles(Indices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    private static GradientMesh[] BuildGradients()
    {
        var sun = new GradientMesh();
        var dapples = new GradientMesh();
        var mist = new GradientMesh();
        var air = new GradientMesh();

        // Pools of uneven light are aligned with the entrance tree's cast shadow.
        Oval(new Vector2(-11.7f, -3.1f), new Vector2(6.1f, 2.15f), 27f, "FFCE80", .24f, sun);
        Oval(new Vector2(-8.4f, -3.65f), new Vector2(4.25f, 1.2f), 27f, "FFD597", .24f, sun);
        Oval(new Vector2(-14.4f, -6.55f), new Vector2(2.7f, .84f), 27f, "EDC679", .16f, sun);
        Oval(new Vector2(-13.23f, -5.28f), new Vector2(3.1f, 1.18f), 27f, "6EE5CF", .11f, sun);
        Oval(new Vector2(-6.0f, -.7f), new Vector2(3.65f, 1.4f), 27f, "FFD899", .19f, sun);

        var random = new System.Random(29);
        for (int index = 0; index < 19; index++)
        {
            float along = (float)random.NextDouble() * 9.2f;
            float side = ((float)random.NextDouble() - .5f) * 1.9f;
            var spot = new Vector2(-14.2f + along * .89f - side * .46f, -6f + along * .46f + side * .89f);
            float width = .17f + (float)random.NextDouble() * .46f;
            Oval(spot, new Vector2(width, width * .49f), 27f, "FCD496", .19f, dapples);
        }

        Oval(new Vector2(-14.9f, 4.1f), new Vector2(8.0f, 2.85f), 4f, "849FAE", .23f, mist);
        Oval(new Vector2(-6.85f, 3.95f), new Vector2(6.65f, 2.8f), -6f, "98B6BE", .23f, mist);
        Oval(new Vector2(-16.0f, 1.55f), new Vector2(5.5f, 1.12f), 5f, "B5CBD0", .10f, mist);
        Oval(new Vector2(-3.5f, 1.8f), new Vector2(4.5f, 1.24f), -5f, "96B7BE", .12f, mist);

        Oval(new Vector2(-12.65f, -4.75f), new Vector2(6.45f, .75f), 27f, "FFE1A9", .10f, air);
        Oval(new Vector2(-12.9f, -2.62f), new Vector2(6.6f, .39f), 27f, "FFE8B9", .066f, air);
        Oval(new Vector2(-10.7f, -5.02f), new Vector2(4.5f, .62f), 27f, "FFE1A9", .072f, air);

        return new[] { sun, dapples, mist, air };

        void Oval(Vector2 center, Vector2 radius, float degrees, string tint, float opacity, GradientMesh layer)
        {
            var vertices = layer.Vertices;
            var colors = layer.Colors;
            var indices = layer.Indices;
            const int sectors = 32;
            const int rings = 4;
            var color = MeshColor(tint);
            int centerIndex = vertices.Count;
            vertices.Add(center);
            colors.Add(new Color(color.r, color.g, color.b, opacity));
            float angle = degrees * Mathf.Deg2Rad;
            Vector2 right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 up = new Vector2(-right.y, right.x);

            for (int ring = 1; ring <= rings; ring++)
            {
                float fraction = ring / (float)rings;
                float alpha = opacity * Mathf.Pow(1f - fraction * fraction, 2f);
                int first = vertices.Count;
                for (int step = 0; step < sectors; step++)
                {
                    float theta = 2f * Mathf.PI * step / sectors;
                    vertices.Add(center + (right * (radius.x * Mathf.Cos(theta)) +
                        up * (radius.y * Mathf.Sin(theta))) * fraction);
                    colors.Add(new Color(color.r, color.g, color.b, alpha));
                    int current = first + step;
                    int next = first + (step + 1) % sectors;
                    if (ring == 1) indices.AddRange(new[] { centerIndex, current, next });
                    else
                    {
                        indices.AddRange(new[] { current - sectors, current, next });
                        indices.AddRange(new[] { current - sectors, next, next - sectors });
                    }
                }
            }
        }
    }

    private static Color ColorFromHex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var color);
        return color;
    }

    private static Color MeshColor(string hex)
    {
        var color = ColorFromHex(hex);
        return QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
    }
}
