using System.Collections;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;

// runs all experiments one by one and writes results to a csv file
public class ExperimentRunner : MonoBehaviour
{
    public CubeSpawner spawner;
    public float measureTime = 15f;   // seconds to measure each run
    public float waitBetween = 2f;    // pause after clearing cubes

    int[] counts = { 100, 500, 1000, 2500, 5000 };
    float[] timesteps = { 0.02f, 0.01f, 0.005f };

    string filePath;
    string status = "";
    int runNumber = 0;
    int totalRuns = 0;

    void Awake()
    {
        // runner controls the spawner, so stop its own start
        spawner.enabled = false;

        // no vsync, no fps limit -> fair measurements
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        // keep full speed even if unity window loses focus
        Application.runInBackground = true;
    }

    void Start()
    {
        string folder = Application.dataPath + "/../Results";
        Directory.CreateDirectory(folder);
        filePath = folder + "/results.csv";
        File.WriteAllText(filePath, "run,experiment,cubes,collider,timestep_s,sleep,avg_fps,min_fps,avg_frame_ms,avg_mainthread_ms,avg_physics_ms,memory_mb\n");

        StartCoroutine(RunAll());
    }

    IEnumerator RunAll()
    {
        // exp 1-2: all counts x collider x timestep (sleep on)
        totalRuns = counts.Length * 2 * timesteps.Length + counts.Length;

        foreach (float step in timesteps)
        {
            foreach (int n in counts)
            {
                yield return RunOne("A_full", n, false, step, true);
                yield return RunOne("A_full", n, true, step, true);
            }
        }

        // exp 3: sleep off (box collider, 0.02 s)
        foreach (int n in counts)
        {
            yield return RunOne("B_nosleep", n, false, 0.02f, false);
        }

        status = "all done! results: " + filePath;
        Debug.Log(status);
    }

    IEnumerator RunOne(string exp, int n, bool mesh, float step, bool sleep)
    {
        runNumber++;
        string colName = mesh ? "mesh" : "box";
        status = "run " + runNumber + "/" + totalRuns + "  " + n + " cubes, " + colName + ", step " + step + ", sleep " + sleep;
        Debug.Log(status);

        Time.fixedDeltaTime = step;
        spawner.Spawn(n, mesh, sleep);

        // profiler recorders (values are in nanoseconds / bytes)
        ProfilerRecorder physicsRec = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "Physics.Simulate");
        ProfilerRecorder mainRec = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        ProfilerRecorder memRec = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");

        float timer = 0f;
        int frames = 0;
        float worstFrame = 0f;
        double physicsSum = 0;
        double mainSum = 0;

        yield return null; // skip spawn frame

        while (timer < measureTime)
        {
            float dt = Time.unscaledDeltaTime;
            timer += dt;
            frames++;
            if (dt > worstFrame) worstFrame = dt;

            physicsSum += physicsRec.LastValue / 1e6; // ns -> ms
            mainSum += mainRec.LastValue / 1e6;

            yield return null;
        }

        float avgFps = frames / timer;
        float minFps = 1f / worstFrame;
        float avgFrameMs = timer * 1000f / frames;
        double avgMain = mainSum / frames;
        double avgPhysics = physicsSum / frames;
        double memMb = memRec.LastValue / (1024.0 * 1024.0);

        physicsRec.Dispose();
        mainRec.Dispose();
        memRec.Dispose();

        // invariant culture so decimals use a dot, not a comma
        CultureInfo ci = CultureInfo.InvariantCulture;
        string line = string.Join(",",
            runNumber, exp, n, colName, step.ToString(ci), sleep,
            avgFps.ToString("F1", ci), minFps.ToString("F1", ci), avgFrameMs.ToString("F2", ci),
            avgMain.ToString("F2", ci), avgPhysics.ToString("F2", ci), memMb.ToString("F0", ci));
        File.AppendAllText(filePath, line + "\n");

        // clean up before next run
        spawner.Clear();
        yield return new WaitForSeconds(waitBetween);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 24;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 70, 1200, 40), status, style);
    }
}
