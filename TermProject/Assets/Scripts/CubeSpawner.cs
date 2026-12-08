using UnityEngine;

// drops many cubes with rigidbody to test physics cost
public class CubeSpawner : MonoBehaviour
{
    public int cubeCount = 1000;          // how many cubes
    public bool useMeshCollider = false;  // false = box collider
    public bool allowSleep = true;        // false = cubes never sleep
    public float fixedTimestep = 0.02f;   // physics step in seconds
    public float spacing = 1.5f;          // distance between cubes (m)
    public float startHeight = 5f;        // first layer height (m)
    public int randomSeed = 42;           // same rotations every run

    void Start()
    {
        // if the experiment runner or the demo runner is on, it controls spawning
        ExperimentRunner runner = GetComponent<ExperimentRunner>();
        if (runner != null && runner.enabled)
        {
            return;
        }
        DemoRunner demo = GetComponent<DemoRunner>();
        if (demo != null && demo.enabled)
        {
            return;
        }

        // manual mode: spawn once with inspector values
        Time.fixedDeltaTime = fixedTimestep;
        Spawn(cubeCount, useMeshCollider, allowSleep);
    }

    public void Spawn(int count, bool meshCollider, bool sleep)
    {
        Random.InitState(randomSeed);

        int perRow = 20;               // 20 x 20 cubes in one layer
        int perLayer = perRow * perRow;
        float half = (perRow - 1) * spacing / 2f;

        for (int i = 0; i < count; i++)
        {
            // grid position so cubes dont start inside each other
            float x = (i % perRow) * spacing - half;
            float z = ((i / perRow) % perRow) * spacing - half;
            float y = startHeight + (i / perLayer) * spacing;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Cube_" + i;
            cube.transform.parent = transform;
            cube.transform.position = new Vector3(x, y, z);
            cube.transform.rotation = Random.rotation; // so they tumble

            if (meshCollider)
            {
                DestroyImmediate(cube.GetComponent<BoxCollider>());
                MeshCollider mc = cube.AddComponent<MeshCollider>();
                mc.convex = true; // rigidbody needs convex mesh
            }

            Rigidbody rb = cube.AddComponent<Rigidbody>();
            if (!sleep)
            {
                rb.sleepThreshold = 0f; // never goes to sleep
            }
        }
    }

    public void Clear()
    {
        // remove all cubes
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}
