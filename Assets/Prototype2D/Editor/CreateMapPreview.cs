// PROTOTYPE - NOT FOR PRODUCTION
// A visual-only concept preview of Thanh Van village.
// Date: 2026-11-30
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateMapPreview
{
    [MenuItem("Tools/Prototype 2D/Open Village Concept")]
    public static void OpenVillageConcept()
    {
        const string imagePath = "Assets/Prototype2D/ThanhVanMapConcept.png";
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(imagePath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.SaveAndReimport();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(imagePath);
        camera.orthographicSize = sprite.bounds.size.y * 0.52f;
        var village = new GameObject("Thanh Van - visual concept");
        village.AddComponent<SpriteRenderer>().sprite = sprite;
        EditorSceneManager.SaveScene(scene, "Assets/Prototype2D/ThanhVanConcept.unity");
    }
}
