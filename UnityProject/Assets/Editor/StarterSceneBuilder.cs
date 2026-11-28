using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class StarterSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Main.unity";

    static StarterSceneBuilder()
    {
        EditorApplication.delayCall += EnsureStarterScene;
    }

    private static void EnsureStarterScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            return;

        if (!File.Exists(ScenePath))
            CreateStarterScene();

        AddSceneToBuildSettings();
    }

    private static void CreateStarterScene()
    {
        Directory.CreateDirectory("Assets/Scenes");

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.72f);

        CreateBlock(
            "Ground",
            new Vector3(0f, -0.12f, 0f),
            new Vector3(120f, 0.2f, 120f),
            new Color(0.28f, 0.48f, 0.29f),
            true
        );

        CreateBlock(
            "Road",
            new Vector3(0f, 0.005f, 0f),
            new Vector3(100f, 0.02f, 8f),
            new Color(0.18f, 0.19f, 0.21f),
            false
        );

        CreateBlock(
            "RoadSidewalk",
            new Vector3(0f, 0.025f, 5f),
            new Vector3(100f, 0.04f, 1.2f),
            new Color(0.55f, 0.56f, 0.58f),
            false
        );

        CreateBuilding("House_A", new Vector3(-9f, 2f, 10f), new Vector3(7f, 4f, 7f), new Color(0.72f, 0.66f, 0.54f));
        CreateBuilding("House_B", new Vector3(9f, 2.5f, 12f), new Vector3(8f, 5f, 7f), new Color(0.62f, 0.68f, 0.76f));
        CreateBuilding("House_C", new Vector3(-14f, 2f, -10f), new Vector3(7f, 4f, 8f), new Color(0.72f, 0.58f, 0.52f));
        CreateBuilding("House_D", new Vector3(12f, 3f, -12f), new Vector3(9f, 6f, 8f), new Color(0.67f, 0.70f, 0.62f));

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 3f);
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.22f, 0.42f, 0.92f));
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.45f;
        characterController.center = Vector3.zero;
        characterController.stepOffset = 0.3f;
        player.AddComponent<PlayerController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();

        FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
        follow.SetTarget(player.transform);
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 4.2f, -6.5f);
        cameraObject.transform.LookAt(player.transform.position + Vector3.up);

        GameObject sun = new GameObject("Directional Light");
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
        Debug.Log("EZID: starter scene created at " + ScenePath);
    }

    private static void CreateBuilding(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = name;
        building.transform.position = position;
        building.transform.localScale = scale;
        building.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);

        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = name + "_Roof";
        roof.transform.position = position + Vector3.up * (scale.y * 0.5f + 0.2f);
        roof.transform.localScale = new Vector3(scale.x + 0.5f, 0.4f, scale.z + 0.5f);
        roof.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.25f, 0.27f, 0.31f));
    }

    private static void CreateBlock(string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);

        if (!collider)
            Object.DestroyImmediate(block.GetComponent<BoxCollider>());
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(
            EditorBuildSettings.scenes
        );

        bool alreadyAdded = false;
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path == ScenePath)
            {
                alreadyAdded = true;
                break;
            }
        }

        if (!alreadyAdded)
        {
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
