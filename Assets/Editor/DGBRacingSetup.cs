using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class DGBRacingSetup : EditorWindow
{
    [MenuItem("DGB-RACING/Create Racing Scene")]
    public static void CreateRacingScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects,
            NewSceneMode.Single
        );

        Material road = CreateMaterial("Road", Color.gray);
        Material grass = CreateMaterial("Grass", new Color(0.12f, 0.35f, 0.12f));
        Material barrier = CreateMaterial("Barrier", Color.red);
        Material carMaterial = CreateMaterial("Car", Color.blue);

        CreateCube("Ground",
            new Vector3(0, -0.6f, 0),
            new Vector3(100, 1, 100), grass);

        CreateCube("Main Road",
            new Vector3(0, 0, 0),
            new Vector3(18, 0.2f, 70), road);

        CreateCube("Road Cross 1",
            new Vector3(0, 0, 30),
            new Vector3(65, 0.2f, 15), road);

        CreateCube("Road Cross 2",
            new Vector3(0, 0, -30),
            new Vector3(65, 0.2f, 15), road);

        CreateCube("Left Barrier",
            new Vector3(-10, 1, 0),
            new Vector3(1, 2, 75), barrier);

        CreateCube("Right Barrier",
            new Vector3(10, 1, 0),
            new Vector3(1, 2, 75), barrier);

        CreateCube("Start Barrier",
            new Vector3(0, 1, -34),
            new Vector3(20, 2, 1), barrier);

        GameObject car = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        car.name = "Player Car";
        car.transform.position = new Vector3(0, 1, -25);
        car.transform.localScale = new Vector3(2, 1, 4);
        car.GetComponent<Renderer>().material = carMaterial;

        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 2f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        GameObject camera = Camera.main.gameObject;
        camera.name = "Race Camera";
        camera.transform.position = new Vector3(0, 15, -40);
        camera.transform.rotation = Quaternion.Euler(20, 0, 0);

        camera.GetComponent<Camera>().fieldOfView = 65;

        GameObject light = new GameObject("Race Sun");
        Light sun = light.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);

        EditorSceneManager.SaveScene(
            scene,
            "Assets/Scenes/DGBRacing_Main.unity"
        );

        Debug.Log("DGB-RACING scene created!");
    }

    static Material CreateMaterial(string name, Color color)
    {
        Material material = new Material(
            Shader.Find("Standard")
        );

        material.name = name;
        material.color = color;
        return material;
    }

    static void CreateCube(
        string name,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = material;
    }
}