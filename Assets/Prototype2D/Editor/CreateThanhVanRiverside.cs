// PROTOTYPE - NOT FOR PRODUCTION
// Question: Does this riverside route read well from the gameplay camera?
// Date: 2026-12-01
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateThanhVanRiverside
{
    private const string Root = "Assets/Prototype2D/";
    private const string Art = Root + "RiversideArt/";
    private static readonly Vector2[] Route = {
        new Vector2(-7,-12), new Vector2(-7,-5.7f), new Vector2(-5.3f,-3.3f),
        new Vector2(-3.2f,-1.7f), new Vector2(.8f,.2f), new Vector2(3.2f,2.4f), new Vector2(6.5f,3.8f)
    };

    [MenuItem("Tools/Prototype 2D/Create Thanh Van Riverside")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Gameplay Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 5.4f;
        camera.transform.position = new Vector3(-7,-6.5f,-10);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.16f,.24f,.21f);

        Place("Riverside terrain", Ground(), Vector2.zero, 40, -100);
        var tree = Crop("Peach", "VillageArt/PeachTree.png", new Rect(0,0,1,1));
        var lantern = Crop("Lantern", "VillageArt/Lantern.png", new Rect(0,0,1,1));
        var house = Crop("TeaHouse", "PixelArt/VillageProps.png", new Rect(0,.5f,.5f,.5f));
        var rock = Crop("Rocks", "PixelArt/VillageProps.png", new Rect(0,0,.5f,.5f));
        var bamboo = Crop("Bamboo", "PixelArt/VillageProps.png", new Rect(.5f,.5f,.5f,.5f));
        var shadow = Shadow();
        Prop("Tea house", house, shadow, new Vector2(6.5f,4.7f), 5.8f);
        Prop("Old peach tree", tree, shadow, new Vector2(-1.5f,-.7f), 5.1f);
        Prop("Lantern at the tea house", lantern, shadow, new Vector2(4.2f,3f), .85f);
        Prop("Lantern at the bridge", lantern, shadow, new Vector2(-8.8f,-5.7f), .85f);
        Prop("Riverside rocks", rock, shadow, new Vector2(-3.7f,-5.7f), 1.8f);
        Prop("Rocks by the bend", rock, shadow, new Vector2(2.6f,-2.5f), 2f);
        Prop("Bamboo at the bend", bamboo, shadow, new Vector2(-6.8f,-.7f), 2.9f);
        Prop("Bamboo behind the tea house", bamboo, shadow, new Vector2(9.4f,5.1f), 3.2f);
        Prop("Bamboo on the north bank", bamboo, shadow, new Vector2(-10f,1.4f), 3.4f);
        Prop("Peach at the eastern edge", tree, shadow, new Vector2(11f,1.1f), 4.6f);
        Prop("Peach beyond the lane", tree, shadow, new Vector2(1.3f,6f), 4f);

        var player = new GameObject("Player").AddComponent<RiversidePlayer>();
        player.transform.position = new Vector2(-7,-10.65f);
        player.gameplayCamera = camera;
        var playerShadow = Place("Player shadow", shadow, Vector2.zero, .96f, -5);
        playerShadow.transform.SetParent(player.transform, false);
        playerShadow.transform.localPosition = Vector3.zero;
        playerShadow.transform.localScale = new Vector3(playerShadow.transform.localScale.x, .7f, 1f);
        player.character = Place("Wandering cultivator", Hero(), Vector2.zero, .83f, 206);
        player.character.transform.SetParent(player.transform, false);
        EditorSceneManager.SaveScene(scene, Root + "ThanhVanRiverside.unity");
        AssetDatabase.SaveAssets();
    }

    private static void Prop(string name, Sprite sprite, Sprite shadow, Vector2 foot, float width)
    {
        var contact = Place(name + " shadow", shadow, foot + new Vector2(.16f,-.06f), width * .8f, -5);
        contact.transform.localScale = new Vector3(contact.transform.localScale.x, width * .26f, 1);
        Place(name, sprite, foot, width, 100 - Mathf.RoundToInt(foot.y * 10));
    }

    private static SpriteRenderer Place(string name, Sprite sprite, Vector2 position, float width, int order)
    {
        var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
        renderer.transform.position = position;
        renderer.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return renderer;
    }

    private static Sprite Crop(string name, string source, Rect region)
    {
        var texture = new Texture2D(2,2);
        texture.LoadImage(System.IO.File.ReadAllBytes(Root + source));
        var pixels = texture.GetPixels(
            Mathf.RoundToInt(region.x * texture.width), Mathf.RoundToInt(region.y * texture.height),
            Mathf.RoundToInt(region.width * texture.width), Mathf.FloorToInt(region.height * texture.height));
        int width = Mathf.RoundToInt(region.width * texture.width);
        int height = pixels.Length / width;
        int left = width, right = 0, bottom = height, top = 0;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            if (pixels[y * width + x].a < .38f) continue;
            left = Mathf.Min(left,x); right = Mathf.Max(right,x);
            bottom = Mathf.Min(bottom,y); top = Mathf.Max(top,y);
        }
        var cropped = new Texture2D(right - left + 1, top - bottom + 1, TextureFormat.RGBA32, false);
        for (int y = bottom; y <= top; y++)
            cropped.SetPixels(0, y - bottom, cropped.width, 1, texture.GetPixels(
                Mathf.RoundToInt(region.x * texture.width) + left,
                Mathf.RoundToInt(region.y * texture.height) + y, cropped.width, 1));
        return Save(name, cropped, new Vector2(.5f,.07f));
    }

    private static Sprite Ground()
    {
        var texture = new Texture2D(1280,768,TextureFormat.RGBA32,false);
        var colors = new Color32[texture.width * texture.height];
        var random = new System.Random(27);
        for (int row = 0; row < texture.height; row++)
        for (int col = 0; col < texture.width; col++)
        {
            var p = new Vector2((col + .5f) / 32 - 20, (row + .5f) / 32 - 12);
            float coarse = Mathf.PerlinNoise(p.x * .21f + 32, p.y * .21f + 32);
            float fine = Mathf.PerlinNoise(p.x * 2.1f + 50, p.y * 2.1f + 50);
            float grit = (float)random.NextDouble();
            float river = Mathf.Abs(p.y + 7 - Mathf.Sin(p.x * .23f) * 1.15f);
            float path = Mathf.Min(RouteDistance(p) - 1.05f, Vector2.Distance(p,new Vector2(6.5f,3.7f)) - 2.3f);
            Color c = Color.Lerp(new Color(.19f,.32f,.22f), new Color(.42f,.52f,.29f), coarse);
            if (fine > .72f && grit > .81f) c = Color.Lerp(c, new Color(.61f,.65f,.34f), .36f);

            float dirt = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.18f,.24f,path + (fine - .5f) * .52f));
            c = Color.Lerp(c, Color.Lerp(new Color(.49f,.37f,.25f),new Color(.72f,.60f,.42f),coarse), dirt);
            if (river < 1.57f + fine * .32f)
            {
                c = Color.Lerp(new Color(.35f,.38f,.31f), new Color(.60f,.57f,.44f), fine);
                if (river < 1.35f + (fine - .5f) * .16f)
                {
                    float ripple = Mathf.Pow(Mathf.Max(0, Mathf.Sin(p.y * 24 + coarse * 7)),8) * Mathf.Max(0,(fine - .43f) * 1.4f);
                    c = Color.Lerp(new Color(.08f,.28f,.30f), new Color(.36f,.64f,.57f), Mathf.Clamp01(.26f * coarse + .29f * river + ripple));
                }
            }

            float bridgeX = Mathf.Abs(p.x + 7);
            if (bridgeX < 1.20f && Mathf.Abs(p.y + 8.15f) < 1.88f)
            {
                int plank = Mathf.FloorToInt((p.y + 11) * 5.6f);
                float seam = Mathf.Repeat((p.y + 11) * 5.6f,1);
                c = Color.Lerp(new Color(.36f,.23f,.16f),new Color(.67f,.48f,.29f),
                    .26f + .44f * Mathf.PerlinNoise(plank * .73f,2) + fine * .15f);
                if (seam < .15f) c *= .65f;
                if (bridgeX > 1.04f) c = seam < .3f ? new Color(.30f,.19f,.13f) : new Color(.55f,.39f,.23f);
            }
            colors[row * texture.width + col] = c * (.94f + grit * .10f);
        }
        texture.SetPixels32(colors);
        return Save("Ground",texture,new Vector2(.5f,.5f));
    }

    private static float RouteDistance(Vector2 p)
    {
        float nearest = float.MaxValue;
        for (int i = 1; i < Route.Length; i++)
        {
            Vector2 start = Route[i - 1];
            Vector2 line = Route[i] - start;
            float t = Mathf.Clamp01(Vector2.Dot(p - start,line) / line.sqrMagnitude);
            nearest = Mathf.Min(nearest,Vector2.Distance(p,start + line * t));
        }
        return nearest;
    }

    private static Sprite Shadow()
    {
        var texture = new Texture2D(64,24,TextureFormat.RGBA32,false);
        for (int y = 0; y < texture.height; y++)
        for (int x = 0; x < texture.width; x++)
        {
            var offset = new Vector2((x + .5f) / 32 - 1,(y + .5f) / 12 - 1);
            texture.SetPixel(x,y,new Color(.05f,.09f,.07f,.43f * Mathf.Pow(Mathf.Max(0,1 - offset.sqrMagnitude),2)));
        }
        return Save("ContactShadow",texture,new Vector2(.5f,.5f));
    }

    private static Sprite Hero()
    {
        string[] rows = {
            ".......ooo.......","......ossso......","......oswso......",".....oswwwso.....",
            "...oosssssssoo...","..osssssssssso..","...ooofffoo.....",".....offhfo.....",
            "......ofoo......",".....oteeto.....","....oteeweto....","...oteeweeto....",
            "...oteewteoo....","....oeeoweo.....","....oeeoeeo.....","....ooooooo.....",
            ".....oo.oo......","....ooo.ooo....."
        };
        var texture = new Texture2D(17,rows.Length,TextureFormat.RGBA32,false);
        for (int y = 0; y < rows.Length; y++)
        for (int x = 0; x < rows[y].Length; x++)
        {
            Color color = rows[y][x] switch {
                'o' => new Color(.14f,.13f,.19f), 's' => new Color(.52f,.61f,.61f),
                'w' => new Color(.92f,.9f,.76f), 'f' => new Color(.89f,.69f,.49f),
                'h' => new Color(.27f,.22f,.28f), 't' => new Color(.19f,.36f,.39f),
                'e' => new Color(.33f,.58f,.57f), _ => Color.clear
            };
            texture.SetPixel(x,rows.Length - y - 1,color);
        }
        return Save("Cultivator",texture,new Vector2(.5f,0));
    }

    private static Sprite Save(string name, Texture2D texture, Vector2 pivot)
    {
        string path = Art + name + ".png";
        texture.Apply();
        System.IO.File.WriteAllBytes(path,texture.EncodeToPNG());
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        importer.SetTextureSettings(settings);
        importer.spritePixelsPerUnit = 32;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
