using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using MedievalEmpires;
using MedievalEmpires.Map;
using MedievalEmpires.UI;

[InitializeOnLoad]
public static class PrototypeSceneSetup
{
    static PrototypeSceneSetup() { EditorApplication.delayCall += EnsureScene; }
    [MenuItem("The New Dawn/Create Prototype Scene")]
    public static void EnsureScene()
    {
        const string path = "Assets/Scenes/Prototype.unity";
        if (System.IO.File.Exists(path)) { AddToBuild(path); return; }
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraGO = new GameObject("Main Camera");
        cameraGO.tag = "MainCamera"; cameraGO.transform.position = new Vector3(0,0,-10);
        var cam = cameraGO.AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 8; cam.backgroundColor = new Color(.16f,.17f,.19f);
        cameraGO.AddComponent<AudioListener>(); cameraGO.AddComponent<MapCameraController>();
        var world = new GameObject("WorldMap");
        var map = world.AddComponent<MapSceneBuilder>();
        var json = Resources.Load<TextAsset>("world_map_1250");
        var so = new SerializedObject(map); so.FindProperty("mapJson").objectReferenceValue = json; so.ApplyModifiedPropertiesWithoutUndo();
        var bootstrap = new GameObject("GameBootstrap"); bootstrap.AddComponent<CampaignBootstrap>();
        EditorSceneManager.SaveScene(scene, path); AddToBuild(path);
    }
    static void AddToBuild(string path) { var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); if (!scenes.Exists(s=>s.path==path)) { scenes.Add(new EditorBuildSettingsScene(path,true)); EditorBuildSettings.scenes=scenes.ToArray(); } }
}
