# SWE 585 Term Project – Option A (Single Challenge)

**Topic:** Performance cost of large numbers of physics objects (Rigidbody) in Unity

**Student:** Yalım Özçağlayan – 2025719117  
**Unity Version:** 6000.3.26f1 (URP)

## Road Map

<table>
  <tr><th>Week</th><th>Work</th><th>Status</th></tr>
  <tr><td>18.11 – 24.11</td><td>Build the test scene, spawner script and FPS counter</td><td>Done</td></tr>
  <tr><td>25.11 – 01.12</td><td>Run experiments for all parameters, collect profiler data</td><td>Done</td></tr>
  <tr><td>02.12 – 08.12</td><td>Apply optimizations and measure again, compare results</td><td>Done</td></tr>
  <tr><td>09.12 – 12.12</td><td>Prepare graphs, write final report, record short video</td><td>Done</td></tr>
</table>

## Week 1 – Test Scene

**Scene:** `Assets/Scenes/PhysicsTest.unity`

- Flat ground (50 m x 50 m) with 4 walls so cubes stay inside
- `Spawner` object with `CubeSpawner.cs`: drops N cubes with Rigidbody in a 20 x 20 grid, layer by layer
- `FpsCounter.cs`: shows FPS and frame time (ms) on screen
- Same camera, light and random seed in every run → repeatable

**Parameters (set in the Inspector on `Spawner`):**

- `cubeCount` – object count (100 / 500 / 1000 / 2500 / 5000)
- `useMeshCollider` – Box Collider vs Mesh Collider (convex)
- `fixedTimestep` – physics step (0.02 / 0.01 / 0.005 s)

**How to run:** open the scene, select `Spawner`, set the parameters, press Play. Open *Window → Analysis → Profiler* to see the Physics time on the CPU.

## Experiments (ExperimentRunner.cs)

Add `ExperimentRunner` to the `Spawner` object (tick it) and press Play. It runs 35 experiments automatically (about 10 minutes) and writes `Results/results.csv`:

- Experiment A: 5 cube counts × Box/Mesh collider × 3 fixed timesteps (sleep on) = 30 runs
- Experiment B: 5 cube counts, Box collider, Δt = 0.02 s, sleep off = 5 runs
- Each run measures 15 s: average FPS, min FPS, frame time, main thread time, physics time (`Physics.Simulate`), memory

Untick `ExperimentRunner` to use `CubeSpawner` alone with the Inspector values (manual mode, used for the Profiler screenshots).

## Video demo (DemoRunner.cs)

Tick `DemoRunner` instead of `ExperimentRunner` to run a short demo for the video: 5 tests (1000 cubes Box Δt 0.02 s; 5000 cubes Box Δt 0.02 / 0.01 / 0.005 s; 5000 cubes Mesh Δt 0.005 s). The light tests run 8 s, the heavy ones 25 s. An on-screen panel shows the live and average FPS and physics time. No CSV is written.

## Results and Report

- `Results/results.csv` – final run (used in the report)
- `Results/results_run1.csv` – first run, kept for transparency (run 7 was slowed down because the Unity window lost focus; fixed with `Application.runInBackground = true`)
- `Results/SWE585_TermProject_Results.xlsx` – tables and charts
- `Docs/SWE585_TermProject_Final_Report_Yalim_Ozcaglayan.pdf` (and `.docx`) – final report
- `Docs/profiler_*.png` – Unity Profiler screenshots
- `Docs/SWE585_TermProject_Demo_Yalim_Ozcaglayan.mp4` – short demo video (1:41)
