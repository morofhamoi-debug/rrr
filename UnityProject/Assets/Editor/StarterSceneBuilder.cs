using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class StarterSceneBuilder
{
    public const string ScenePath = "Assets/Scenes/Main.unity";

    static StarterSceneBuilder()
    {
        EditorApplication.delayCall += EnsureStarterScene;
    }

    public static void EnsureStarterScene()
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

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.64f, 0.67f, 0.72f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.66f, 0.72f, 0.78f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 35f;
        RenderSettings.fogEndDistance = 110f;

        Material grass = MakeMaterial(new Color(0.27f, 0.43f, 0.25f));
        Material asphalt = MakeMaterial(new Color(0.16f, 0.17f, 0.19f));
        Material sidewalk = MakeMaterial(new Color(0.52f, 0.54f, 0.56f));
        Material line = MakeMaterial(new Color(0.93f, 0.82f, 0.34f));
        Material blue = MakeMaterial(new Color(0.18f, 0.40f, 0.88f));
        Material dark = MakeMaterial(new Color(0.10f, 0.11f, 0.13f));
        Material glass = MakeMaterial(new Color(0.30f, 0.56f, 0.70f));

        CreateBlock("Ground", new Vector3(0f, -0.16f, 0f), new Vector3(120f, 0.3f, 120f), grass, true);
        CreateBlock("MainRoad", new Vector3(0f, 0.005f, 0f), new Vector3(100f, 0.04f, 9f), asphalt, false);
        CreateBlock("Sidewalk_North", new Vector3(0f, 0.045f, 5.2f), new Vector3(100f, 0.12f, 1.4f), sidewalk, true);
        CreateBlock("Sidewalk_South", new Vector3(0f, 0.045f, -5.2f), new Vector3(100f, 0.12f, 1.4f), sidewalk, true);

        for (int x = -44; x <= 44; x += 8)
            CreateBlock("Road_Marking_" + x, new Vector3(x, 0.031f, 0f), new Vector3(3.2f, 0.025f, 0.16f), line, false);

        CreateBuilding("House_A", new Vector3(-13f, 2.2f, 11f), new Vector3(8f, 4.4f, 8f), new Color(0.72f, 0.64f, 0.52f), glass, dark);
        CreateBuilding("House_B", new Vector3(0f, 2.7f, 12f), new Vector3(8f, 5.4f, 8f), new Color(0.58f, 0.66f, 0.74f), glass, dark);
        CreateBuilding("House_C", new Vector3(14f, 2.1f, 11f), new Vector3(8f, 4.2f, 8f), new Color(0.72f, 0.57f, 0.50f), glass, dark);
        CreateBuilding("House_D", new Vector3(-13f, 2.3f, -11f), new Vector3(8f, 4.6f, 8f), new Color(0.65f, 0.70f, 0.58f), glass, dark);
        CreateBuilding("House_E", new Vector3(2f, 2.6f, -12f), new Vector3(8f, 5.2f, 8f), new Color(0.68f, 0.63f, 0.72f), glass, dark);
        CreateBuilding("House_F", new Vector3(16f, 2f, -11f), new Vector3(8f, 4f, 8f), new Color(0.72f, 0.67f, 0.54f), glass, dark);

        CreateTree(new Vector3(-23f, 0f, 7f));
        CreateTree(new Vector3(25f, 0f, 7f));
        CreateTree(new Vector3(-23f, 0f, -7f));
        CreateTree(new Vector3(25f, 0f, -7f));
        CreateStreetLight(new Vector3(-7f, 0f, 6f), dark);
        CreateStreetLight(new Vector3(12f, 0f, -6f), dark);
        CreateCar("ParkedCar_A", new Vector3(-5f, 0.55f, -2.7f), new Color(0.72f, 0.16f, 0.13f), glass, dark);
        CreateCar("ParkedCar_B", new Vector3(9f, 0.55f, 2.7f), new Color(0.14f, 0.28f, 0.65f), glass, dark);

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = blue;
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.42f;
        characterController.center = Vector3.zero;
        characterController.stepOffset = 0.3f;
        characterController.slopeLimit = 45f;
        characterController.skinWidth = 0.08f;
        player.AddComponent<PlayerController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 150f;
        cameraObject.AddComponent<AudioListener>();
        FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
        follow.SetTarget(player.transform);
        player.GetComponent<PlayerController>().SetCamera(follow);
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 4f, -6f);
        cameraObject.transform.LookAt(player.transform.position + Vector3.up);

        GameObject sun = new GameObject("Directional Light");
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.05f;
        sunlight.shadows = LightShadows.None;
        sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        AddSceneToBuildSettings();
        Debug.Log("EZID: generated playable 3D starter scene at " + ScenePath);
    }

    private static void CreateBuilding(string name, Vector3 position, Vector3 scale, Color color, Material glass, Material roof)
    {
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = name;
        building.transform.position = position;
        building.transform.localScale = scale;
        building.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);

        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = name + "_Roof";
        top.transform.position = position + Vector3.up * (scale.y * 0.5f + 0.12f);
        top.transform.localScale = new Vector3(scale.x + 0.35f, 0.24f, scale.z + 0.35f);
        top.GetComponent<Renderer>().sharedMaterial = roof;

        for (int floor = 0; floor < 2; floor++)
        {
            for (int window = -1; window <= 1; window++)
            {
                GameObject pane = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pane.name = name + "_Window";
                pane.transform.position = new Vector3(position.x + window * (scale.x * 0.27f), position.y - scale.y * 0.18f + floor * 1.35f, position.z - scale.z * 0.501f);
                pane.transform.localScale = new Vector3(0.9f, 0.75f, 0.05f);
                pane.GetComponent<Renderer>().sharedMaterial = glass;
                Object.DestroyImmediate(pane.GetComponent<BoxCollider>());
            }
        }
    }

    private static void CreateTree(Vector3 position)
    {
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Tree_Trunk";
        trunk.transform.position = position + Vector3.up * 1.1f;
        trunk.transform.localScale = new Vector3(0.28f, 1.1f, 0.28f);
        trunk.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.32f, 0.22f, 0.14f));
        Object.DestroyImmediate(trunk.GetComponent<CapsuleCollider>());

        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Tree_Crown";
        crown.transform.position = position + Vector3.up * 2.6f;
        crown.transform.localScale = new Vector3(2f, 2.2f, 2f);
        crown.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.19f, 0.37f, 0.19f));
        Object.DestroyImmediate(crown.GetComponent<SphereCollider>());
    }

    private static void CreateStreetLight(Vector3 position, Material dark)
    {
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "StreetLight_Pole";
        pole.transform.position = position + Vector3.up * 2.2f;
        pole.transform.localScale = new Vector3(0.09f, 2.2f, 0.09f);
        pole.GetComponent<Renderer>().sharedMaterial = dark;
        Object.DestroyImmediate(pole.GetComponent<CapsuleCollider>());

        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lamp.name = "StreetLight_Lamp";
        lamp.transform.position = position + new Vector3(0.35f, 4.35f, 0f);
        lamp.transform.localScale = new Vector3(0.75f, 0.16f, 0.35f);
        lamp.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.94f, 0.88f, 0.62f));
        Object.DestroyImmediate(lamp.GetComponent<BoxCollider>());
    }

    private static void CreateCar(string name, Vector3 position, Color color, Material glass, Material wheels)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = name;
        body.transform.position = position;
        body.transform.localScale = new Vector3(3.2f, 0.7f, 1.45f);
        body.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = name + "_Cabin";
        cabin.transform.position = position + new Vector3(-0.15f, 0.55f, 0f);
        cabin.transform.localScale = new Vector3(1.55f, 0.72f, 1.25f);
        cabin.GetComponent<Renderer>().sharedMaterial = glass;
        Object.DestroyImmediate(cabin.GetComponent<BoxCollider>());

        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = name + "_Wheel";
                wheel.transform.position = position + new Vector3(axle * 1.05f, -0.28f, side * 0.74f);
                wheel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.42f, 0.16f, 0.42f);
                wheel.GetComponent<Renderer>().sharedMaterial = wheels;
                Object.DestroyImmediate(wheel.GetComponent<CapsuleCollider>());
            }
        }
    }

    private static void CreateBlock(string name, Vector3 position, Vector3 scale, Material material, bool keepCollider)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().sharedMaterial = material;
        if (!keepCollider)
            Object.DestroyImmediate(block.GetComponent<BoxCollider>());
    }

    private static Material MakeMaterial(Color color)
    {
        const string folder = "Assets/GeneratedMaterials";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "GeneratedMaterials");

        string materialPath = folder + "/M_" + ColorUtility.ToHtmlStringRGBA(color) + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (existing != null)
            return existing;

        Shader shader = Shader.Find("Standard");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Diffuse");
        if (shader == null)
            throw new System.InvalidOperationException("No compatible Unity shader was found.");

        Material material = new Material(shader);
        material.name = Path.GetFileNameWithoutExtension(materialPath);
        material.color = color;
        AssetDatabase.CreateAsset(material, materialPath);
        return material;
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool exists = false;

        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path == ScenePath)
            {
                exists = true;
                break;
            }
        }

        if (!exists)
        {
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
