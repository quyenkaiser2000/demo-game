// PROTOTYPE - NOT FOR PRODUCTION
// Creates a pixel art village scene for style evaluation.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreatePixelVillage
{
    [MenuItem("Tools/Prototype 2D/Create Pixel Village")]
    public static void Create()
    {
        const string path = "Assets/Prototype2D/PixelArt/VillageSheet.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        const string propsPath = "Assets/Prototype2D/PixelArt/VillageProps.png";
        var propsImporter = (TextureImporter)AssetImporter.GetAtPath(propsPath);
        propsImporter.textureType = TextureImporterType.Default;
        propsImporter.filterMode = FilterMode.Point;
        propsImporter.mipmapEnabled = false;
        propsImporter.alphaIsTransparency = true;
        propsImporter.SaveAndReimport();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 4.6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.32f, 0.46f, 0.18f);
        var village = new GameObject("Pixel village").AddComponent<PixelVillage>();
        village.sheet = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        village.props = AssetDatabase.LoadAssetAtPath<Texture2D>(propsPath);
        EditorSceneManager.SaveScene(scene, "Assets/Prototype2D/PixelVillage.unity");
    }
}
