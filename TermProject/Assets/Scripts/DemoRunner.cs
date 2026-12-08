using System.Collections;
using Unity.Profiling;
using UnityEngine;

// short demo for the video: runs 5 tests and shows live numbers on screen
// (no csv, the real measurements are done by ExperimentRunner)
public class DemoRunner : MonoBehaviour
{
    public CubeSpawner spawner;
    public float testTime = 14f;    // seconds per test
    public float waitBetween = 2f;  // pause between tests

    // demo tests: cubes, mesh collider, timestep
    int[] counts = { 1000, 5000, 5000, 5000, 5000 };
    bool[] mesh = { false, false, false, false, true };
    float[] steps = { 0.02f, 0.02f, 0.01f, 0.005f, 0.005f };

    string title = "";
    string info = "";
    float fps;
    float physicsMs;
    float timeLeft;

    ProfilerRecorder physicsRec;

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.runInBackground = true;

        physicsRec = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "Physics.Simulate");
        StartCoroutine(RunDemo());
    }

    IEnumerator RunDemo()
    {
        for (int i = 0; i < counts.Length; i++)
        {
            string col = mesh[i] ? "Mesh" : "Box";
            title = "Test " + (i + 1) + " / " + counts.Length;
            info = counts[i] + " cubes  ·  " + col + " collider  ·  timestep " + steps[i] + " s";

            Time.fixedDeltaTime = steps[i];
            spawner.Spawn(counts[i], mesh[i], true);

            timeLeft = testTime;
            while (timeLeft > 0f)
            {
                timeLeft -= Time.unscaledDeltaTime;
                yield return null;
            }

            spawner.Clear();
            title = "next test...";
            info = "";
            yield return new WaitForSecondsRealtime(waitBetween);
        }

        title = "Demo finished";
        info = "full results: Results/results.csv";
    }

    void Update()
    {
        // smooth the numbers so they are readable on video
        float dt = Time.unscaledDeltaTime;
        if (dt > 0f)
        {
            fps = Mathf.Lerp(fps, 1f / dt, 0.05f);
        }
        physicsMs = Mathf.Lerp(physicsMs, physicsRec.LastValue / 1e6f, 0.05f);
    }

    void OnDestroy()
    {
        physicsRec.Dispose();
    }

    void OnGUI()
    {
        // dark panel in the top left corner
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(10, 10, 760, 230), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle big = new GUIStyle();
        big.fontSize = 40;
        big.fontStyle = FontStyle.Bold;
        big.normal.textColor = Color.white;

        GUIStyle mid = new GUIStyle();
        mid.fontSize = 28;
        mid.normal.textColor = new Color(0.85f, 0.9f, 1f);

        GUIStyle num = new GUIStyle();
        num.fontSize = 36;
        num.fontStyle = FontStyle.Bold;
        num.normal.textColor = fps < 60f ? new Color(1f, 0.45f, 0.2f) : new Color(0.4f, 1f, 0.5f);

        GUI.Label(new Rect(30, 25, 740, 50), title, big);
        GUI.Label(new Rect(30, 80, 740, 40), info, mid);

        if (info != "" && title.StartsWith("Test"))
        {
            GUI.Label(new Rect(30, 130, 360, 50), "FPS: " + fps.ToString("F0"), num);
            GUI.Label(new Rect(330, 130, 440, 50), "Physics: " + physicsMs.ToString("F1") + " ms", num);
            GUI.Label(new Rect(30, 190, 740, 40), "time left: " + Mathf.CeilToInt(timeLeft) + " s", mid);
        }
    }
}
