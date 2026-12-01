// PROTOTYPE - NOT FOR PRODUCTION
// Question: Does moving through a top-down 2D space feel suitable for Tien Lo Ky Duyen?
// Date: 2026-11-30
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreatePrototypeScene
{
    [MenuItem("Tools/Prototype 2D/Create Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<TopDownPrototype>();
        EditorSceneManager.SaveScene(scene, "Assets/Prototype2D/TopDownPrototype.unity");
    }
}
