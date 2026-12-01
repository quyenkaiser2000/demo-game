// PROTOTYPE - NOT FOR PRODUCTION
// Creates a scene containing Unity-generated geometry only.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateProceduralVillage
{
    [MenuItem("Tools/Prototype 2D/Create Geometry Village")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 0, -10);
        var camera = cam.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.31f, 0.48f, 0.27f);
        new GameObject("Geometry village").AddComponent<ProceduralVillage>();
        EditorSceneManager.SaveScene(scene, "Assets/Prototype2D/GeometryVillage.unity");
    }
}
