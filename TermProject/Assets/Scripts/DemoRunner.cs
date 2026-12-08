using System.Collections;
using Unity.Profiling;
using UnityEngine;

// short demo for the video: runs 5 tests and shows live and average numbers on screen
// (no csv, the real measurements are done by ExperimentRunner)
public class DemoRunner : MonoBehaviour
{
    public CubeSpawner spawner;
    public float waitBetween = 2f;  // pause between tests

    // demo tests: cubes, mesh collider, timestep, seconds
    int[] counts = { 1000, 5000, 5000, 5000, 5000 };
    bool[] mesh = { false, false, false, false, true };
    float[] steps = { 0.02f, 0.02f, 0.01f, 0.005f, 0.005f };
    float[] times = { 8f, 8f, 8f, 25f, 25f };  // heavy tests run longer so the average settles

    string title = "";
    string info = "";
    bool running = false;

    // live values (smoothed)
    float fps;
    float physicsMs;

    // averages since the test started
    float runTime;
    int frames;
    double physicsSum;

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
            yield return null; // skip spawn frame

            // reset averages
            runTime = 0f;
            frames = 0;
            physicsSum = 0;
            timeLeft = times[i];
            running = true;

            while (timeLeft > 0f)
            {
                timeLeft -= Time.unscaledDeltaTime;
                yield return null;
            }

            running = false;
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
        float dt = Time.unscaledDeltaTime;
        float ms = physicsRec.LastValue / 1e6f;

        // smooth the live numbers so they are readable on video
        if (dt > 0f)
        {
            fps = Mathf.Lerp(fps, 1f / dt, 0.05f);
        }
        physicsMs = Mathf.Lerp(physicsMs, ms, 0.05f);

        // averages for the current test
        if (running)
        {
            runTime += dt;
            frames++;
            physicsSum += ms;
        }
    }

    void OnDestroy()
    {
        physicsRec.Dispose();
    }

    void OnGUI()
    {
        // dark panel in the top left corner
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(10, 10, 800, 280), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle big = new GUIStyle();
        big.fontSize = 40;
        big.fontStyle = FontStyle.Bold;
        big.normal.textColor = Color.white;

        GUIStyle mid = new GUIStyle();
        mid.fontSize = 28;
        mid.normal.textColor = new Color(0.85f, 0.9f, 1f);

        GUI.Label(new Rect(30, 25, 760, 50), title, big);
        GUI.Label(new Rect(30, 80, 760, 40), info, mid);

        if (running && frames > 0)
        {
            float avgFps = frames / runTime;
            float avgPhysics = (float)(physicsSum / frames);

            GUIStyle num = new GUIStyle();
            num.fontSize = 34;
            num.fontStyle = FontStyle.Bold;
            num.normal.textColor = fps < 60f ? new Color(1f, 0.45f, 0.2f) : new Color(0.4f, 1f, 0.5f);

            GUIStyle avg = new GUIStyle(num);
            avg.normal.textColor = avgFps < 60f ? new Color(1f, 0.45f, 0.2f) : new Color(0.4f, 1f, 0.5f);

            GUI.Label(new Rect(30, 130, 140, 45), "now", mid);
            GUI.Label(new Rect(140, 125, 260, 45), "FPS " + fps.ToString("F0"), num);
            GUI.Label(new Rect(400, 125, 400, 45), "Physics " + physicsMs.ToString("F1") + " ms", num);

            GUI.Label(new Rect(30, 185, 140, 45), "avg", mid);
            GUI.Label(new Rect(140, 180, 260, 45), "FPS " + avgFps.ToString("F0"), avg);
            GUI.Label(new Rect(400, 180, 400, 45), "Physics " + avgPhysics.ToString("F1") + " ms", avg);

            GUI.Label(new Rect(30, 240, 760, 40), "time left: " + Mathf.CeilToInt(timeLeft) + " s", mid);
        }
    }
}
