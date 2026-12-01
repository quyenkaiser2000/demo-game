// PROTOTYPE - NOT FOR PRODUCTION
// Rebuildable village art and VFX experiment.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateVillageSlice
{
    [MenuItem("Tools/Prototype 2D/Create Living Village")]
    public static void Create()
    {
        var stone = Import("Stone.png");
        var tree = Import("PeachTree.png");
        var lantern = Import("Lantern.png");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 0, -10);
        var camera = cam.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5;
        camera.backgroundColor = new Color(0.25f, 0.34f, 0.26f);
        SpriteObject("Stone plaza", stone, Vector2.zero, 11, 0);
        SpriteObject("Peach tree", tree, new Vector2(-3.5f, 1.2f), 5.7f, 2);
        SpriteObject("Stone lantern left", lantern, new Vector2(-0.5f, -2), 1.4f, 3);
        SpriteObject("Stone lantern right", lantern, new Vector2(3, 0.4f), 1.4f, 3);
        new GameObject("Falling blossoms").AddComponent<VillagePetals>();
        EditorSceneManager.SaveScene(scene, "Assets/Prototype2D/LivingVillage.unity");
    }

    private static Sprite Import(string file)
    {
        string path = "Assets/Prototype2D/VillageArt/" + file;
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void SpriteObject(string name, Sprite sprite, Vector2 position, float width, int order)
    {
        var obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
    }
}
