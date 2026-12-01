// PROTOTYPE - NOT FOR PRODUCTION
// Question: How does the forest tileset read with the Dark Knight at gameplay scale?
// Date: 2026-12-01
using System.IO;
using TealFalconEnemySeries;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;
using TerrainTile = UnityEngine.Tilemaps.Tile;

public static class CreateThanhVanForestTest
{
    public const string ScenePath = "Assets/Prototype2D/ThanhVanForestTest.unity";
    private const string Art = "Assets/HyperLuminal/2D Fantasy Forest Tileset/Tileset/";
    private const string Grass = Art + "grass/grass_day/";
    private const string Road = Art + "dirt_road_network/dirt_road_network_day/";
    private const string TreeAtlas = "Assets/EF_Studio/Fantasy Pixel Trees/Sprites/Default-NoOutline.png";
    private const string EntrancePinePrefab =
        "Assets/Prototype2D/ForestTest/OriginalAncientTree/ThanhVanPillarPine.prefab";
    private const string Tiles = "Assets/Prototype2D/ForestTest/Tiles";
    private const string ShadowSprite = "Assets/Prototype2D/RiversideArt/ContactShadow.png";
    private const float Cell = 1.28f;
    private const int GroundShadowOrder = -480;
    private const float EntranceShadowAngle = -63f;

    [MenuItem("Tools/Prototype 2D/Create Thanh Van Forest Test")]
    public static void CreateFromMenu()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            Create();
    }

    public static void Create()
    {
        Directory.CreateDirectory(Tiles);
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var grid = new GameObject("Terrain Grid").AddComponent<Grid>();
        grid.cellSize = new Vector3(Cell, Cell, 1);
        var ground = Layer(grid, "01 Ground", -501);
        var path = Layer(grid, "02 Footpath", -500);
        var grass = MakeTile(Grass + "grass.png");
        var flowers = MakeTile(Grass + "grass_flowers1.png");
        var mushrooms = MakeTile(Grass + "grass_mushrooms.png");
        var random = new System.Random(1232);
        var limits = new Rect(-14 * Cell, -8 * Cell, 29 * Cell, 17 * Cell);
        for (int y = -8; y < 9; y++)
        for (int x = -14; x < 15; x++)
        {
            double roll = random.NextDouble();
            float patch = Mathf.PerlinNoise(32f + x * .32f, 14f + y * .38f);
            ground.SetTile(new Vector3Int(x,y), patch > .55f && roll < .42 ? flowers :
                patch < .43f && roll < .15 ? mushrooms : grass);
        }
        DrawRoad(path);

        var forest = new GameObject("Forest props").transform;
        // The western gate opens onto a winding trail. The low southern bank
        // leaves a clear sightline from each bend to the next.
        PlaceEntrancePine(forest);
        Tree(forest, "Tree_24_1", -16.65f, .25f, 4.4f);
        Tree(forest, "Tree_6_1", -9.2f, -1.5f, 5.7f);
        Tree(forest, "Tree_17_1", -15.3f, 1.8f, 4.1f);
        Tree(forest, "Tree_7_1", -10.6f, 3.1f, 5.3f);
        Tree(forest, "Tree_6_1", -5.7f, 3.4f, 4.8f);
        Tree(forest, "Tree_17_1", -1.7f, 2.1f, 4.5f);
        Tree(forest, "Tree_5_1", -17.1f, -10.9f, 4.6f);
        Tree(forest, "Tree_7_1", -7.65f, -10.05f, 5.4f);
        Tree(forest, "Tree_24_1", -3.0f, -6.1f, 4.0f);
        Tree(forest, "Tree_6_1", .7f, -6.8f, 5.0f);
        Tree(forest, "Tree_24_1", 5.9f, -4.8f, 4.7f);
        Tree(forest, "Tree_7_1", 8.6f, -2.7f, 5.1f);
        // Blue foliage marks the shrine, leaving an open approach from the west.
        Tree(forest, "Tree_17_1", 3.5f, 6.4f, 4.3f);
        Tree(forest, "Tree_23_1", 8.1f, 6.6f, 6.1f);
        Tree(forest, "Tree_5_1", 13.6f, 5.6f, 5.0f);
        Tree(forest, "Tree_24_1", 15.5f, 1.4f, 4.2f);

        BankStone(forest, -11.8f, -1.85f, .75f);
        BankStone(forest, -11.2f, -1.95f, .35f);
        BankStone(forest, -5.4f, -2.2f, .8f);
        BankStone(forest, -4.75f, -2.15f, .42f);
        BankStone(forest, 1.2f, 2.2f, 1.05f);
        BankStone(forest, .48f, 2.18f, .46f);
        BankStone(forest, 9.75f, 5.55f, .85f);
        BankStone(forest, 11.9f, 5.85f, 1.15f);
        BankStone(forest, 12.6f, 5.55f, .46f);

        var marker = PlaceSprite("Runestone", SpriteAt(
            "Assets/2D_Handpainted_Magical_Rocks_and_Stones/Sprites/Magical_Rock_7.png"),
            new Vector2(10.85f, 5.45f), forest, 1.35f);
        var rune = new GameObject("Rune").AddComponent<SpriteRenderer>();
        rune.transform.SetParent(marker.transform.parent, false);
        rune.sprite = SpriteAt("Assets/2D_Handpainted_Magical_Rocks_and_Stones/Sprites/Rune_7.png");
        rune.transform.localScale = Vector3.one * (.43f / rune.sprite.bounds.size.x);
        rune.transform.localPosition = new Vector3(-.13f, .66f, 0);
        rune.color = new Color(.52f, .89f, 1f);
        rune.sortingOrder = 1;
        FootCollider(marker.gameObject, .39f);
        AddBoundaries(limits);
        EntranceAtmosphere.Apply(ground, path, forest);

        var camera = new GameObject("Gameplay Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 5.4f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.21f,.28f,.16f);
        camera.gameObject.AddComponent<AudioListener>();

        Vector3 start = grid.GetCellCenterWorld(new Vector3Int(-8,-3));
        CreatePlayer(camera, limits, start);
        camera.transform.position = ForestTestPlayer.CameraPosition(camera, limits, start);

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new IOException("Could not save " + ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Saved playable forest scene with Dark Knight and two editable Tilemaps.");
    }

    private static Tilemap Layer(Grid grid, string name, int order)
    {
        var layer = new GameObject(name);
        layer.transform.SetParent(grid.transform, false);
        var tilemap = layer.AddComponent<Tilemap>();
        tilemap.tileAnchor = Vector3.zero;
        layer.AddComponent<TilemapRenderer>().sortingOrder = order;
        return tilemap;
    }

    private static void DrawRoad(Tilemap layer)
    {
        var horizontal = MakeTile(Road + "road_middle_hor.png");
        var horizontalAlt = MakeTile(Road + "road_middle_hor2.png");
        var vertical = MakeTile(Road + "road_middle_ver1.png");
        var verticalAlt = MakeTile(Road + "road_middle_ver2.png");
        var cornerLeftDown = MakeTile(Road + "road_corner.png");
        var cornerRightUp = MakeTile(Road + "road_corner2.png");
        var end = MakeTile(Road + "road_end_hor1.png");

        SetRoad(layer, end, -12, -3, mirrorX: true);
        for (int x = -11; x < -6; x++)
            SetRoad(layer, x % 3 == 0 ? horizontalAlt : horizontal, x, -3);
        SetRoad(layer, cornerLeftDown, -6, -3, mirrorY: true);
        for (int y = -2; y < 0; y++)
            SetRoad(layer, y == -1 ? verticalAlt : vertical, -6, y);
        SetRoad(layer, cornerRightUp, -6, 0, mirrorY: true);
        for (int x = -5; x < 2; x++)
            SetRoad(layer, x % 3 == 0 ? horizontalAlt : horizontal, x, 0);
        SetRoad(layer, cornerLeftDown, 2, 0, mirrorY: true);
        for (int y = 1; y < 3; y++)
            SetRoad(layer, y == 1 ? verticalAlt : vertical, 2, y);
        SetRoad(layer, cornerRightUp, 2, 3, mirrorY: true);
        for (int x = 3; x < 8; x++)
            SetRoad(layer, x % 3 == 0 ? horizontalAlt : horizontal, x, 3);
        SetRoad(layer, end, 8, 3);
    }

    private static void SetRoad(Tilemap layer, TerrainTile tile, int x, int y, bool mirrorX = false, bool mirrorY = false)
    {
        var cell = new Vector3Int(x, y);
        layer.SetTile(cell, tile);
        // The imported sprites have a bottom-left pivot, so a mirror needs a cell-sized offset.
        var offset = new Vector3(mirrorX ? Cell : 0, mirrorY ? Cell : 0, 0);
        var scale = new Vector3(mirrorX ? -1 : 1, mirrorY ? -1 : 1, 1);
        layer.SetTransformMatrix(cell, Matrix4x4.TRS(offset, Quaternion.identity, scale));
    }

    private static TerrainTile MakeTile(string spritePath)
    {
        var path = Tiles + "/" + Path.GetFileNameWithoutExtension(spritePath) + ".asset";
        var tile = AssetDatabase.LoadAssetAtPath<TerrainTile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<TerrainTile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        tile.sprite = SpriteAt(spritePath);
        tile.flags = TileFlags.LockColor;
        tile.colliderType = TerrainTile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    private static Sprite SpriteAt(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        return sprite != null ? sprite : throw new IOException("Missing sprite: " + path);
    }

    private static void BankStone(Transform parent, float x, float y, float width)
    {
        var stone = PlaceSprite("Mossbank stone", SpriteAt(
            "Assets/2D_Handpainted_Magical_Rocks_and_Stones/Sprites/Magical_Rock_7.png"),
            new Vector2(x,y), parent, width);
        stone.color = new Color(.66f, .74f, .61f);
        if (width >= .7f) FootCollider(stone.gameObject, width * .26f);
    }

    private static void PlaceEntrancePine(Transform parent)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EntrancePinePrefab);
        if (prefab == null) throw new IOException("Missing entrance pine prefab: " + EntrancePinePrefab);
        var pine = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        pine.transform.position = new Vector3(-13.89f, -6.45f, 0f);
        pine.GetComponent<SortingGroup>().sortingOrder = Mathf.RoundToInt(-pine.transform.position.y * 32f);
    }

    private static void Tree(Transform parent, string spriteName, float x, float y, float width)
    {
        var sprite = System.Array.Find(AssetDatabase.LoadAllAssetRepresentationsAtPath(TreeAtlas),
            asset => asset is Sprite && asset.name == spriteName) as Sprite;
        if (sprite == null) throw new IOException("Missing forest prop sprite: " + spriteName);
        var renderer = PlaceSprite(spriteName, sprite, new Vector2(x,y), parent, width);
        FootCollider(renderer.gameObject, width * .115f);
        var shadows = GroundShadows("Tree ground shadows", renderer.transform.parent, GroundShadowOrder);
        AddShadow(shadows, "Canopy shade", new Vector2(.29f, -.20f) * width,
            new Vector2(.94f, .46f) * width, -28f, .90f);
        AddShadow(shadows, "Outer canopy shade", new Vector2(.49f, -.28f) * width,
            new Vector2(.56f, .33f) * width, -28f, .55f);
        AddShadow(shadows, "Trunk contact", new Vector2(.045f, -.025f) * width,
            new Vector2(.35f, .17f) * width, -18f, .96f);
    }

    private static Transform GroundShadows(string name, Transform caster, int order)
    {
        var group = new GameObject(name).AddComponent<SortingGroup>();
        group.transform.SetParent(caster, false);
        // Follow the caster's transform while sorting with the terrain, below every actor.
        group.sortAtRoot = true;
        group.sortingOrder = order;
        return group.transform;
    }

    private static void AddShadow(Transform parent, string name, Vector2 offset, Vector2 size,
        float angle, float opacity)
    {
        var shadow = new GameObject(name).AddComponent<SpriteRenderer>();
        shadow.transform.SetParent(parent, false);
        shadow.sprite = SpriteAt(ShadowSprite);
        var bounds = shadow.sprite.bounds.size;
        shadow.transform.localScale = new Vector3(size.x / bounds.x, size.y / bounds.y, 1f);
        shadow.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        shadow.transform.localPosition = offset;
        shadow.color = new Color(.76f, .88f, 1f, opacity);
    }

    private static SpriteRenderer PlaceSprite(string name, Sprite sprite, Vector2 foot, Transform parent, float width)
    {
        var prop = new GameObject(name);
        prop.transform.SetParent(parent, false);
        prop.transform.position = foot;
        var group = prop.AddComponent<SortingGroup>();
        group.sortingOrder = Mathf.RoundToInt(-foot.y * 32f);

        var art = new GameObject("Sprite").AddComponent<SpriteRenderer>();
        art.transform.SetParent(prop.transform, false);
        art.sprite = sprite;
        float scale = width / sprite.bounds.size.x;
        art.transform.localScale = Vector3.one * scale;
        art.transform.localPosition = new Vector3(-sprite.bounds.center.x, -sprite.bounds.min.y, 0f) * scale;
        return art;
    }

    private static void FootCollider(GameObject prop, float radius)
    {
        var collider = prop.transform.parent.gameObject.AddComponent<CircleCollider2D>();
        collider.radius = radius;
        collider.offset = new Vector2(0,.19f);
    }

    private static void AddBoundaries(Rect map)
    {
        var edge = new GameObject("Forest boundary").AddComponent<EdgeCollider2D>();
        edge.points = new[] {
            new Vector2(map.xMin,map.yMin), new Vector2(map.xMin,map.yMax),
            new Vector2(map.xMax,map.yMax), new Vector2(map.xMax,map.yMin), new Vector2(map.xMin,map.yMin)
        };
    }

    private static void CreatePlayer(Camera camera, Rect map, Vector3 start)
    {
        const string prefabPath = "Assets/Dark Knight/Prefabs/Dark Knight.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) throw new IOException("Missing prefab: " + prefabPath);

        var visuals = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(visuals, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        Object.DestroyImmediate(visuals.GetComponent<DarkKnightController>());
        foreach (var audio in visuals.GetComponentsInChildren<AudioSource>(true)) Object.DestroyImmediate(audio);
        foreach (var joint in visuals.GetComponentsInChildren<Joint2D>(true)) Object.DestroyImmediate(joint);
        foreach (var collider in visuals.GetComponentsInChildren<Collider2D>(true)) Object.DestroyImmediate(collider);
        foreach (var rigidbody in visuals.GetComponentsInChildren<Rigidbody2D>(true)) Object.DestroyImmediate(rigidbody);

        var player = new GameObject("Player - Dark Knight");
        player.transform.position = start;
        var sorting = player.AddComponent<SortingGroup>();
        sorting.sortingOrder = Mathf.RoundToInt(-start.y * 32f);
        var shadows = GroundShadows("Dark Knight ground shadow", player.transform, GroundShadowOrder + 1);
        AddShadow(shadows, "Foot contact", Vector2.zero,
            new Vector2(.96f, .42f), 0f, .85f);
        var shadowDirection = (Vector2)(Quaternion.Euler(0, 0, EntranceShadowAngle) * Vector3.up);
        // The oval sprite's long axis is X, while the tree silhouette grows along Y.
        AddShadow(shadows, "Directional player shadow", shadowDirection * .52f,
            new Vector2(1.64f, .48f), EntranceShadowAngle + 90f, 1f);
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var feet = player.AddComponent<CircleCollider2D>();
        feet.radius = .22f;
        feet.offset = new Vector2(0, .1f);

        var facing = new GameObject("Facing").transform;
        facing.SetParent(player.transform, false);
        visuals.transform.SetParent(facing, false);
        var renderers = visuals.GetComponentsInChildren<SpriteRenderer>();
        var unlit = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        if (unlit == null) throw new IOException("Missing URP sprite material.");
        Bounds bounds = renderers[0].bounds;
        foreach (var renderer in renderers)
        {
            renderer.sharedMaterial = unlit;
            bounds.Encapsulate(renderer.bounds);
        }
        float scale = 1.65f / bounds.size.y;
        visuals.transform.localScale = Vector3.one * scale;
        visuals.transform.localPosition = (new Vector3(start.x, start.y, 0)
            - new Vector3(bounds.center.x, bounds.min.y, 0)) * scale;

        var mover = player.AddComponent<ForestTestPlayer>();
        mover.gameplayCamera = camera;
        mover.animator = visuals.GetComponentInChildren<Animator>();
        mover.appearance = facing;
        mover.sorting = sorting;
        mover.terrainBounds = map;
    }
}
