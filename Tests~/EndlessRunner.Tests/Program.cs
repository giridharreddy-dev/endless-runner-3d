using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityObject = UnityEngine.Object;

namespace EndlessRunner.Tests
{
    internal static class Assert
    {
        public static void True(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Assertion failed: " + message);
        }

        public static void False(bool condition, string message)
        {
            if (condition) throw new InvalidOperationException("Assertion failed (expected false): " + message);
        }

        public static void Equal<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException(
                    string.Format("{0}: expected <{1}>, actual <{2}>", message, expected, actual));
            }
        }

        public static void Near(float expected, float actual, float tolerance, string message)
        {
            if (Math.Abs(expected - actual) > tolerance)
            {
                throw new InvalidOperationException(
                    string.Format("{0}: expected ~{1}, actual {2}", message, expected, actual));
            }
        }
    }

    internal static class Program
    {
        private static int Main(string[] args)
        {
            var tests = new List<(string Name, Action Body)>
            {
                ("Button.Right stays within 3 lanes and preserves Y/Z", TestButtonRightClampsAndPreservesYZ),
                ("Button.play and Menu reset timeScale and skip when transitioning", TestButtonPlayAndMenu),
                ("Road wraps without seam drift and pauses at timeScale=0", TestRoadWrapAndPause),
                ("Coin and Obstacle respect timeScale=0 and destroy past threshold", TestCoinAndObstacleMovement),
                ("CoinSwamp spawns by elapsed time, skips null lanes, avoids overlaps", TestCoinSwampTimeBasedAndOverlapSafe),
                ("ObstacleSpawner.HasNearbyItem detects Coin/Obstacle tags without GC", TestObstacleSpawnerOverlap),
                ("Player handles null Animator, lane bounds, roll collider, coin double-trigger", TestPlayerBehaviorAndSafety),
                ("Player triggers GameOver once and recovers timeScale on destroy", TestPlayerGameOverAndCleanup),
                ("SoundManager enforces singleton, catches PlayerPrefs errors, caches clips", TestSoundManagerHardening),
                ("PauseMenu toggles timeScale, guards transitions, restores on destroy", TestPauseMenuLifecycle),
                ("SceneTransition guards empty names and resets state when callback throws", TestSceneTransitionHardening),
                ("CameraShake handles zero duration and restores pose on OnDisable", TestCameraShakeSafety),
                ("MobileActionButton resets stale touch timestamp after unscaledTime reset", TestMobileActionButtonTouchGuard),
                ("Repository scenes and .meta files are consistent", TestRepositoryIntegrity)
            };

            int passed = 0;
            foreach (var test in tests)
            {
                ResetEnvironment();
                try
                {
                    test.Body();
                    passed++;
                    Console.WriteLine("[PASS] " + test.Name);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("[FAIL] " + test.Name + " -> " + ex.Message);
                    return 1;
                }
            }

            Console.WriteLine(string.Format("All {0}/{1} tests passed.", passed, tests.Count));
            return 0;
        }

        private static void ResetEnvironment()
        {
            UnityObject.ResetRegistry();
            SceneManager.Reset();
            PlayerPrefs.ClearAll();
            Resources.Assets.Clear();
            Resources.LoadCount = 0;
            Physics.OverlapResults.Clear();
            Input.DownKeys.Clear();
            Input.simulateMouseWithTouches = true;
            Time.timeScale = 1f;
            Time.deltaTime = 0.016f;
            Time.unscaledDeltaTime = 0.016f;
            Time.unscaledTime = 1f;
            Application.QuitCallCount = 0;
            AudioListener.volume = 1f;
            Camera.main = null;
            EventSystem.current = new EventSystem();
            MonoBehaviour.RunCoroutinesSynchronously = false;
            UnityEngine.Random.NextFixedInt = -1;
            Debug.LoggedExceptions.Clear();
            ResetStaticField(typeof(SoundManager), "instance", null);
            ResetStaticField(typeof(SoundManager), "initialized", false);
            ResetStaticField(typeof(SoundManager), "isMuted", false);
            var cache = GetStaticField<Dictionary<string, AudioClip>>(typeof(SoundManager), "clipCache");
            if (cache != null) cache.Clear();
            ResetStaticField(typeof(SceneTransition), "instance", null);
            ResetStaticField(typeof(MobileActionButton), "lastAnyTouchTime", -10f);
        }

        private static void InvokeMethod(object target, string name, params object[] args)
        {
            MethodInfo m = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.True(m != null, "Missing method " + name);
            m.Invoke(target, args);
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo f = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.True(f != null, "Missing field " + name);
            f.SetValue(target, value);
        }

        private static T GetField<T>(object target, string name)
        {
            FieldInfo f = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.True(f != null, "Missing field " + name);
            return (T)f.GetValue(target);
        }

        private static void ResetStaticField(Type type, string name, object value)
        {
            FieldInfo f = type.GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (f != null) f.SetValue(null, value);
        }

        private static T GetStaticField<T>(Type type, string name)
        {
            FieldInfo f = type.GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            return f != null ? (T)f.GetValue(null) : default(T);
        }

        private static void TestButtonRightClampsAndPreservesYZ()
        {
            var go = new GameObject("Runner");
            go.transform.position = new Vector3(0f, 1.5f, 12f);
            var btn = go.AddComponent<Button>();

            btn.Right();
            Assert.Near(2f, go.transform.position.x, 0.001f, "Move from center to right lane");
            Assert.Near(1.5f, go.transform.position.y, 0.001f, "Y preserved");
            Assert.Near(12f, go.transform.position.z, 0.001f, "Z preserved");

            btn.Right();
            Assert.Near(2f, go.transform.position.x, 0.001f, "Clamped at right lane (+2)");
        }

        private static void TestButtonPlayAndMenu()
        {
            MonoBehaviour.RunCoroutinesSynchronously = false;
            var go = new GameObject("MenuButtons");
            var btn = go.AddComponent<Button>();
            Time.timeScale = 0f;

            SceneManager.NextAsyncOperationFactory = _ => new AsyncOperation { progress = 0.5f, isDone = false };
            btn.play();
            Assert.Near(1f, Time.timeScale, 0.001f, "play resets timeScale");
            Assert.True(SceneTransition.IsTransitioning, "SceneTransition active");
            Assert.Equal(1, SceneManager.LoadedScenes.Count, "Loaded 1 scene");
            Assert.Equal("1", SceneManager.LoadedScenes[0], "Scene '1' requested");

            // Calling Menu while already transitioning should be ignored
            btn.Menu();
            Assert.Equal(1, SceneManager.LoadedScenes.Count, "Second call ignored during active transition");
        }

        private static void TestRoadWrapAndPause()
        {
            var go = new GameObject("Road");
            go.transform.position = new Vector3(0f, 0f, -49.5f);
            var road = go.AddComponent<Road>();

            Time.timeScale = 0f;
            Time.deltaTime = 0.1f;
            InvokeMethod(road, "Update");
            Assert.Near(-49.5f, go.transform.position.z, 0.001f, "Road does not move when paused");

            Time.timeScale = 1f;
            Time.deltaTime = 0.1f; // moves -1.0 -> -50.5, wraps +200 -> 149.5 (no seam drift!)
            InvokeMethod(road, "Update");
            Assert.Near(149.5f, go.transform.position.z, 0.001f, "Road wraps preserving overshoot");
        }

        private static void TestCoinAndObstacleMovement()
        {
            var coinGo = new GameObject("Coin");
            coinGo.transform.position = new Vector3(0f, 1f, -19.5f);
            var coin = coinGo.AddComponent<Coin>();

            Time.timeScale = 0f;
            Time.deltaTime = 0.1f;
            InvokeMethod(coin, "Update");
            Assert.False(coinGo.IsDestroyed, "Paused coin stays alive");

            Time.timeScale = 1f;
            InvokeMethod(coin, "Update");
            Assert.True(coinGo.IsDestroyed, "Coin destroyed past destroyZ");

            var obsGo = new GameObject("Obstacle");
            obsGo.transform.position = new Vector3(0f, 0.7f, -19.5f);
            var obs = obsGo.AddComponent<Obstacle>();
            Time.deltaTime = 0.1f;
            InvokeMethod(obs, "Update");
            Assert.True(obsGo.IsDestroyed, "Obstacle destroyed past destroyZ");
        }

        private static void TestCoinSwampTimeBasedAndOverlapSafe()
        {
            var spawnerGo = new GameObject("CoinSwamp");
            var swamp = spawnerGo.AddComponent<CoinSwamp>();
            var coinPrefab = new GameObject("CoinPrefab");
            var lane0 = new GameObject("Lane0");
            lane0.transform.position = new Vector3(-2f, 1f, 50f);
            var lane2 = new GameObject("Lane2");
            lane2.transform.position = new Vector3(2f, 1f, 50f);

            swamp.coin = coinPrefab;
            swamp.coinPos = new Transform[] { lane0.transform, null, lane2.transform };
            InvokeMethod(swamp, "Start");

            // Overlap present blocks spawning cleanly
            var obs = new GameObject("BlockingObstacle");
            obs.tag = "Obstacle";
            var obsCol = obs.AddComponent<Collider>();
            Physics.OverlapResults.Add(obsCol);

            Time.deltaTime = 0.7f; // past 0.6s initialDelay
            InvokeMethod(swamp, "Update");
            Assert.Equal(0, UnityObject.InstantiatedPrefabs.Count, "No coin spawned when all lanes blocked");

            // Clear overlap -> spawns one coin safely skipping null lane entry
            Physics.OverlapResults.Clear();
            UnityEngine.Random.NextFixedInt = 1; // points to null lane, must advance to lane2
            Time.deltaTime = 0.9f;
            InvokeMethod(swamp, "Update");
            Assert.Equal(1, UnityObject.InstantiatedPrefabs.Count, "Coin spawned on valid non-null lane");
            Assert.Near(2f, UnityObject.InstantiatedPrefabs[0].transform.position.x, 0.001f, "Skipped null lane to lane2");
        }

        private static void TestObstacleSpawnerOverlap()
        {
            var buffer = new Collider[8];
            var coinGo = new GameObject("Coin") { tag = "Coin" };
            var coinCol = coinGo.AddComponent<Collider>();
            var playerGo = new GameObject("Player") { tag = "Player" };
            var playerCol = playerGo.AddComponent<Collider>();

            Physics.OverlapResults.Add(playerCol);
            Assert.False(ObstacleSpawner.HasNearbyItem(Vector3.zero, 1.5f, buffer), "Player tag ignored");

            Physics.OverlapResults.Add(coinCol);
            Assert.True(ObstacleSpawner.HasNearbyItem(Vector3.zero, 1.5f, buffer), "Coin tag detected");
        }

        private static void TestPlayerBehaviorAndSafety()
        {
            var playerGo = new GameObject("Player");
            var rb = playerGo.AddComponent<Rigidbody>();
            var cap = playerGo.AddComponent<CapsuleCollider>();
            cap.height = 2.0f;
            cap.radius = 0.5f;
            cap.center = new Vector3(0f, 1.0f, 0f);
            // Intentionally no Animator attached to verify null safety!
            var player = playerGo.AddComponent<Player>();
            var scoreTextGo = new GameObject("ScoreText");
            player.scoreText = scoreTextGo.AddComponent<Text>();

            InvokeMethod(player, "Start");
            Assert.False(Input.simulateMouseWithTouches, "simulateMouseWithTouches disabled");
            Assert.Equal("Score: 0", player.scoreText.text, "Score text initialized");

            player.MoveRight();
            Assert.Near(2f, playerGo.transform.position.x, 0.001f, "Moved right to +2");

            Time.unscaledTime += 0.2f;
            player.MoveRight();
            Assert.Near(2f, playerGo.transform.position.x, 0.001f, "Clamped at +2");

            player.Jump(); // Must not throw with null Animator
            Assert.True(rb.AppliedForces.Count == 1, "Jump impulse applied");

            // Test Roll collider halving & ground alignment
            rb.velocity = Vector3.zero;
            playerGo.transform.position = Vector3.zero;
            InvokeMethod(player, "ApplyRollCollider");
            Assert.Near(1.0f, cap.height, 0.001f, "Roll halves collider height");
            Assert.Near(0.5f, cap.center.y, 0.001f, "Roll keeps collider bottom at y=0");
            InvokeMethod(player, "RestoreCollider");
            Assert.Near(2.0f, cap.height, 0.001f, "Collider height restored");

            // Test coin double-trigger protection
            var coinGo = new GameObject("Coin") { tag = "Coin" };
            var coinCol = coinGo.AddComponent<Collider>();
            InvokeMethod(player, "OnTriggerEnter", coinCol);
            Assert.False(coinCol.enabled, "Coin collider disabled immediately on collection");
            Assert.Equal("Score: 1", player.scoreText.text, "Score incremented to 1");
        }

        private static void TestPlayerGameOverAndCleanup()
        {
            var playerGo = new GameObject("Player");
            playerGo.AddComponent<Rigidbody>();
            var player = playerGo.AddComponent<Player>();
            InvokeMethod(player, "Start");

            var obsGo = new GameObject("Obs") { tag = "Obstacle" };
            var obsCol = obsGo.AddComponent<Collider>();
            InvokeMethod(player, "OnTriggerEnter", obsCol);
            Assert.True(player.HasEnded, "Player marked ended");

            // Simulate premature destruction while timeScale=0 and no active transition
            Time.timeScale = 0f;
            UnityObject.Destroy(playerGo);
            Assert.Near(1f, Time.timeScale, 0.001f, "OnDestroy restores timeScale when no transition active");
        }

        private static void TestSoundManagerHardening()
        {
            PlayerPrefs.ThrowOnAccess = true;
            SoundManager.SetMuted(true); // Must not throw
            Assert.True(SoundManager.IsMuted, "Muted state updated despite PlayerPrefs failure");

            var go1 = new GameObject("SM1");
            var sm1 = go1.AddComponent<SoundManager>();
            var go2 = new GameObject("SM2");
            var sm2 = go2.AddComponent<SoundManager>();
            Assert.True(go2.IsDestroyed || sm2 != null, "Singleton guard triggered on duplicate SoundManager");
            Assert.True(go2.IsDestroyed, "Duplicate SoundManager destroyed");
            Assert.False(go1.IsDestroyed, "Primary SoundManager kept");

            // Resource caching test
            SoundManager.SetMuted(false);
            Resources.Assets["Audio/click"] = new AudioClip("click");
            SoundManager.PlayResource("Audio/click");
            SoundManager.PlayResource("Audio/click");
            Assert.Equal(1, Resources.LoadCount, "AudioClip cached after first load");
        }

        private static void TestPauseMenuLifecycle()
        {
            var panelGo = new GameObject("PausePanel");
            var pmGo = new GameObject("PauseMenu");
            var pm = pmGo.AddComponent<PauseMenu>();
            SetField(pm, "pausePanel", panelGo);
            InvokeMethod(pm, "Start");

            Assert.False(panelGo.activeSelf, "PausePanel hidden on Start");
            Assert.Near(1f, Time.timeScale, 0.001f, "timeScale=1 on Start");

            pm.Pause();
            Assert.Near(0f, Time.timeScale, 0.001f, "timeScale=0 when paused");
            Assert.True(panelGo.activeSelf, "PausePanel shown when paused");

            // Destroying PauseMenu while paused must restore timeScale=1
            UnityObject.Destroy(pmGo);
            Assert.Near(1f, Time.timeScale, 0.001f, "OnDestroy restores timeScale from paused state");
        }

        private static void TestSceneTransitionHardening()
        {
            MonoBehaviour.RunCoroutinesSynchronously = true;
            SceneTransition.Load("");
            Assert.Equal(0, SceneManager.LoadedScenes.Count, "Empty scene name ignored");

            bool callbackRan = false;
            SceneTransition.Load("Menu", 0.01f, () =>
            {
                callbackRan = true;
                throw new InvalidOperationException("Callback boom");
            });

            Assert.True(callbackRan, "Callback executed");
            Assert.Equal(1, Debug.LoggedExceptions.Count, "Callback exception logged safely");
            Assert.False(SceneTransition.IsTransitioning, "IsTransitioning reset in finally block");
            Assert.Near(1f, Time.timeScale, 0.001f, "timeScale restored");
        }

        private static void TestCameraShakeSafety()
        {
            var camGo = new GameObject("Cam");
            camGo.transform.localPosition = new Vector3(0f, 3f, -5f);
            var shake = camGo.AddComponent<CameraShake>();

            shake.TriggerShake(0f); // Should safely no-op without divide-by-zero
            camGo.transform.localPosition = new Vector3(1f, 4f, -4f);
            InvokeMethod(shake, "OnDisable");
            Assert.Near(3f, camGo.transform.localPosition.y, 0.001f, "OnDisable restores defaultLocalPos");
        }

        private static void TestMobileActionButtonTouchGuard()
        {
            var playerGo = new GameObject("Player");
            playerGo.AddComponent<Rigidbody>();
            var player = playerGo.AddComponent<Player>();
            InvokeMethod(player, "Start");

            var btnGo = new GameObject("LeftBtn");
            var mab = btnGo.AddComponent<MobileActionButton>();
            SetField(mab, "player", player);
            SetField(mab, "action", MobileActionButton.ActionType.MoveLeft);

            // Simulate touch at t=50s, then unscaledTime resets to t=0.5s (Domain Reload disabled)
            Time.unscaledTime = 50f;
            mab.OnPointerDown(new PointerEventData { pointerId = 0 });
            mab.OnPointerUp(new PointerEventData { pointerId = 0 });
            Assert.Near(-2f, playerGo.transform.position.x, 0.001f, "Touch triggered MoveLeft");

            // Simulate new play session without domain reload: unscaledTime restarts at 0.5s with new instances
            Time.unscaledTime = 0.5f;
            var playerGo2 = new GameObject("Player2");
            playerGo2.AddComponent<Rigidbody>();
            var player2 = playerGo2.AddComponent<Player>();
            InvokeMethod(player2, "Start");

            var btnGo2 = new GameObject("LeftBtn2");
            var mab2 = btnGo2.AddComponent<MobileActionButton>();
            SetField(mab2, "player", player2);
            SetField(mab2, "action", MobileActionButton.ActionType.MoveLeft);

            mab2.OnPointerDown(new PointerEventData { pointerId = -1 }); // Mouse click
            Assert.Near(-2f, playerGo2.transform.position.x, 0.001f, "Stale touch timestamp reset when unscaledTime restarts");
        }

        private static void TestRepositoryIntegrity()
        {
            string repoRoot = FindRepoRoot();
            string buildSettingsPath = Path.Combine(repoRoot, "ProjectSettings", "EditorBuildSettings.asset");
            Assert.True(File.Exists(buildSettingsPath), "EditorBuildSettings.asset exists");

            string[] lines = File.ReadAllLines(buildSettingsPath);
            int sceneCount = 0;
            foreach (string raw in lines)
            {
                string trimmed = raw.Trim();
                if (trimmed.StartsWith("path: "))
                {
                    string relPath = trimmed.Substring("path: ".Length).Trim();
                    string fullPath = Path.Combine(repoRoot, relPath.Replace('/', Path.DirectorySeparatorChar));
                    Assert.True(File.Exists(fullPath), "Build scene exists: " + relPath);
                    sceneCount++;
                }
            }
            Assert.True(sceneCount >= 4, "Expected at least 4 build scenes");

            string assetsDir = Path.Combine(repoRoot, "Assets");
            string webglDir = Path.Combine(assetsDir, "WebGLTemplates") + Path.DirectorySeparatorChar;

            foreach (string entry in Directory.EnumerateFileSystemEntries(assetsDir, "*", SearchOption.AllDirectories))
            {
                if (entry.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                {
                    string target = entry.Substring(0, entry.Length - 5);
                    Assert.True(File.Exists(target) || Directory.Exists(target), "No orphan .meta file: " + entry);
                }
                else
                {
                    if (entry.StartsWith(webglDir, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(entry + Path.DirectorySeparatorChar, webglDir, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    if (entry.Contains("~"))
                    {
                        continue;
                    }
                    Assert.True(File.Exists(entry + ".meta"), "Missing .meta file for asset: " + entry);
                }
            }
        }

        private static string FindRepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Assets")) &&
                    Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            throw new InvalidOperationException("Could not locate Unity repo root from " + AppContext.BaseDirectory);
        }
    }
}
