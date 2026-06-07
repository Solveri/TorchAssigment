#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// Editor utility - select this GameObject and click
/// "Generate Level" in the Inspector to build the scene.
/// Also works at runtime via GenerateLevel().
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    [Header("Platform Settings")]
    [SerializeField] private int platformCount   = 6;
    [SerializeField] private float platformSpacing = 4f;
    [SerializeField] private float heightStep     = 1.5f;
    [SerializeField] private Vector3 platformScale = new Vector3(4f, 0.3f, 4f);

    [Header("Torch Settings")]
    [SerializeField] private int torchCount = 3;
    [SerializeField] private float torchHeight = 1f; // above platform surface

    [Header("Materials (optional)")]
    [SerializeField] private Material platformMaterial;
    [SerializeField] private Material torchPoleMaterial;

    private GameObject _levelRoot;

    private void Start()
    {
        GenerateLevel();
    }

    public void GenerateLevel()
    {
        // Clean up old level
        if (_levelRoot != null)
            DestroyImmediate(_levelRoot);

        _levelRoot = new GameObject("GeneratedLevel");

        CreateFloor();
        CreatePlatforms();
        CreateTorches();
    }

    // --- Floor -----------------------------------------------

    private void CreateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(_levelRoot.transform);
        floor.transform.position  = new Vector3(0f, -0.15f, 0f);
        floor.transform.localScale = new Vector3(40f, 0.3f, 40f);
        ApplyMaterial(floor, platformMaterial);
    }

    // --- Platforms -------------------------------------------

    private Vector3[] _platformPositions;

    private void CreatePlatforms()
    {
        _platformPositions = new Vector3[platformCount];

        for (int i = 0; i < platformCount; i++)
        {
            float x = i * platformSpacing;
            float y = i * heightStep;
            float z = (i % 2 == 0) ? 0f : platformSpacing * 0.5f; // slight zigzag

            Vector3 pos = new Vector3(x, y, z);
            _platformPositions[i] = pos;

            GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plat.name = $"Platform_{i}";
            plat.transform.SetParent(_levelRoot.transform);
            plat.transform.position   = pos;
            plat.transform.localScale = platformScale;
            ApplyMaterial(plat, platformMaterial);
        }
    }

    // --- Torches ---------------------------------------------

    private void CreateTorches()
    {
        if (_platformPositions == null || _platformPositions.Length == 0) return;

        // Spread torches evenly across platforms (skip platform 0 - start platform)
        int[] torchPlatformIndices = PickSpreadIndices(1, platformCount - 1, torchCount);

        for (int i = 0; i < torchCount; i++)
        {
            int platIdx = torchPlatformIndices[i];
            Vector3 platPos = _platformPositions[platIdx];

            // Torch position: on top of the platform, slightly offset
            Vector3 torchPos = platPos + new Vector3(0.8f, platformScale.y * 0.5f + torchHeight, 0f);

            GameObject torchGO = BuildTorchObject(i);
            torchGO.transform.SetParent(_levelRoot.transform);
            torchGO.transform.position = torchPos;
        }
    }

    private GameObject BuildTorchObject(int index)
    {
        GameObject root = new GameObject($"Torch_{index}");

        // Pole
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Pole";
        pole.transform.SetParent(root.transform);
        pole.transform.localPosition = Vector3.zero;
        pole.transform.localScale    = new Vector3(0.1f, 0.4f, 0.1f);
        ApplyMaterial(pole, torchPoleMaterial);

        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        head.name = "Head";
        head.transform.SetParent(root.transform);
        head.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        head.transform.localScale    = new Vector3(0.18f, 0.12f, 0.18f);

        // Point light (starts disabled - Torch.cs enables it on Light())
        GameObject lightGO = new GameObject("TorchLight");
        lightGO.transform.SetParent(root.transform);
        lightGO.transform.localPosition = new Vector3(0f, 0.65f, 0f);
        Light pointLight = lightGO.AddComponent<Light>();
        pointLight.type      = LightType.Point;
        pointLight.color     = Color.yellow;
        pointLight.intensity = 2f;
        pointLight.range     = 6f;
        pointLight.enabled   = false;

        // Torch component
        Torch torch = root.AddComponent<Torch>();

        return root;
    }

    // --- Helpers ---------------------------------------------

    private int[] PickSpreadIndices(int min, int max, int count)
    {
        count = Mathf.Min(count, max - min + 1);
        int[] indices = new int[count];
        float step = (max - min) / (float)(count - 1 + 1);
        for (int i = 0; i < count; i++)
            indices[i] = Mathf.RoundToInt(min + step * i);
        return indices;
    }

    private void ApplyMaterial(GameObject go, Material mat)
    {
        if (mat == null) return;
        var r = go.GetComponent<Renderer>();
        if (r != null) r.material = mat;
    }
}

// --- Editor Button ------------------------------------------------------------

#if UNITY_EDITOR
[CustomEditor(typeof(LevelGenerator))]
public class LevelGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        GUILayout.Space(8);
        if (GUILayout.Button("Generate Level", GUILayout.Height(30)))
            ((LevelGenerator)target).GenerateLevel();
    }
}
#endif
