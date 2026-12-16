using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeFieldAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public string header { get; private set; }
        public HeaderAttribute(string header) { this.header = header; }
    }

    public enum Space
    {
        World = 0,
        Self = 1
    }

    public enum ForceMode
    {
        Force = 0,
        Impulse = 1
    }

    public enum RenderMode
    {
        ScreenSpaceOverlay = 0
    }

    public enum KeyCode
    {
        None = 0,
        Escape = 27,
        Space = 32,
        A = 97,
        D = 100,
        S = 115,
        W = 119,
        UpArrow = 273,
        DownArrow = 274,
        RightArrow = 275,
        LeftArrow = 276
    }

    public struct Vector2
    {
        public float x;
        public float y;

        public static readonly Vector2 zero = new Vector2(0f, 0f);
        public static readonly Vector2 one = new Vector2(1f, 1f);

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public struct Vector3
    {
        public float x;
        public float y;
        public float z;

        public static readonly Vector3 zero = new Vector3(0f, 0f, 0f);
        public static readonly Vector3 up = new Vector3(0f, 1f, 0f);

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3 operator +(Vector3 a, Vector3 b)
        {
            return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        }

        public static Vector3 operator *(Vector3 a, float d)
        {
            return new Vector3(a.x * d, a.y * d, a.z * d);
        }
    }

    public struct Quaternion
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public static readonly Quaternion identity = new Quaternion(0f, 0f, 0f, 1f);

        public Quaternion(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Quaternion Euler(float x, float y, float z)
        {
            return new Quaternion(x, y, z, 1f);
        }

        public static Quaternion operator *(Quaternion lhs, Quaternion rhs)
        {
            return new Quaternion(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z, lhs.w * rhs.w);
        }
    }

    public struct Color
    {
        public float r;
        public float g;
        public float b;
        public float a;

        public static readonly Color white = new Color(1f, 1f, 1f, 1f);

        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public static class Mathf
    {
        public static float Abs(float f) { return Math.Abs(f); }
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        public static float Clamp01(float value) { return Clamp(value, 0f, 1f); }
        public static float Round(float f) { return (float)Math.Round(f); }
        public static float Min(float a, float b) { return a < b ? a : b; }
        public static float Max(float a, float b) { return a > b ? a : b; }
        public static float Sin(float f) { return (float)Math.Sin(f); }
        public static float Cos(float f) { return (float)Math.Cos(f); }
        public static float PerlinNoise(float x, float y) { return 0.5f; }
        public static bool Approximately(float a, float b)
        {
            return Math.Abs(b - a) < 1e-5f;
        }
    }

    public static class Random
    {
        private static readonly System.Random rng = new System.Random(42);
        public static int NextFixedInt = -1;

        public static int Range(int minInclusive, int maxExclusive)
        {
            if (NextFixedInt >= minInclusive && NextFixedInt < maxExclusive)
            {
                return NextFixedInt;
            }
            return rng.Next(minInclusive, maxExclusive);
        }

        public static float Range(float minInclusive, float maxInclusive)
        {
            return minInclusive + (float)rng.NextDouble() * (maxInclusive - minInclusive);
        }
    }

    public static class Time
    {
        public static float timeScale = 1f;
        public static float deltaTime = 0.016f;
        public static float unscaledDeltaTime = 0.016f;
        public static float unscaledTime = 0f;
    }

    public static class Input
    {
        public static bool simulateMouseWithTouches = true;
        public static readonly HashSet<KeyCode> DownKeys = new HashSet<KeyCode>();

        public static bool GetKeyDown(KeyCode key)
        {
            return DownKeys.Contains(key);
        }
    }

    public static class Application
    {
        public static int QuitCallCount;

        public static void Quit()
        {
            QuitCallCount++;
        }
    }

    public static class Debug
    {
        public static readonly List<Exception> LoggedExceptions = new List<Exception>();

        public static void LogException(Exception exception)
        {
            LoggedExceptions.Add(exception);
        }
    }

    public class Object
    {
        public static readonly List<Object> Registry = new List<Object>();
        public static readonly List<GameObject> InstantiatedPrefabs = new List<GameObject>();
        public static Action<GameObject> OnInstantiate;

        public string name = "";
        public bool IsDestroyed { get; private set; }
        public bool IsPersistent { get; private set; }

        public static void ResetRegistry()
        {
            Registry.Clear();
            InstantiatedPrefabs.Clear();
            OnInstantiate = null;
        }

        public static void DontDestroyOnLoad(Object target)
        {
            if (target != null)
            {
                target.IsPersistent = true;
            }
        }

        public static void Destroy(Object obj)
        {
            if (obj == null)
            {
                return;
            }
            obj.IsDestroyed = true;
            GameObject go = obj as GameObject;
            if (go != null)
            {
                for (int i = 0; i < go.Components.Count; i++)
                {
                    Component comp = go.Components[i];
                    comp.IsDestroyed = true;
                    InvokeLifecycle(comp, "OnDestroy");
                }
            }
            else
            {
                InvokeLifecycle(obj, "OnDestroy");
            }
        }

        public static GameObject Instantiate(GameObject original, Vector3 position, Quaternion rotation)
        {
            GameObject clone = new GameObject(original != null ? original.name : "Clone");
            if (original != null)
            {
                clone.tag = original.tag;
            }
            clone.transform.position = position;
            InstantiatedPrefabs.Add(clone);
            if (OnInstantiate != null)
            {
                OnInstantiate(clone);
            }
            return clone;
        }

        public static T FindObjectOfType<T>() where T : Object
        {
            for (int i = 0; i < Registry.Count; i++)
            {
                T match = Registry[i] as T;
                if (match != null && !match.IsDestroyed)
                {
                    return match;
                }
            }
            return null;
        }

        protected static void InvokeLifecycle(object target, string methodName)
        {
            if (target == null) return;
            MethodInfo method = target.GetType().GetMethod(
                methodName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method != null && method.GetParameters().Length == 0)
            {
                method.Invoke(target, null);
            }
        }
    }

    public class GameObject : Object
    {
        public readonly List<Component> Components = new List<Component>();
        public string tag = "Untagged";
        public bool activeSelf = true;
        public Transform transform { get; private set; }

        public GameObject() : this("GameObject") { }

        public GameObject(string name)
        {
            this.name = name;
            Registry.Add(this);
            Transform tr = new Transform();
            tr.Attach(this);
            transform = tr;
            Components.Add(tr);
            Registry.Add(tr);
        }

        public void SetActive(bool value)
        {
            activeSelf = value;
        }

        public bool CompareTag(string otherTag)
        {
            return string.Equals(tag, otherTag, StringComparison.Ordinal);
        }

        public T AddComponent<T>() where T : Component, new()
        {
            T comp = new T();
            comp.Attach(this);
            Components.Add(comp);
            Registry.Add(comp);
            InvokeLifecycle(comp, "Awake");
            return comp;
        }

        public T GetComponent<T>() where T : class
        {
            for (int i = 0; i < Components.Count; i++)
            {
                T match = Components[i] as T;
                if (match != null && !Components[i].IsDestroyed)
                {
                    return match;
                }
            }
            return null;
        }

        public T GetComponentInChildren<T>(bool includeInactive = false) where T : class
        {
            return GetComponent<T>();
        }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; private set; }
        public Transform transform { get { return gameObject != null ? gameObject.transform : null; } }

        internal void Attach(GameObject owner)
        {
            gameObject = owner;
        }

        public T GetComponent<T>() where T : class
        {
            return gameObject != null ? gameObject.GetComponent<T>() : null;
        }

        public T GetComponentInChildren<T>(bool includeInactive = false) where T : class
        {
            return gameObject != null ? gameObject.GetComponentInChildren<T>(includeInactive) : null;
        }

        public bool CompareTag(string otherTag)
        {
            return gameObject != null && gameObject.CompareTag(otherTag);
        }
    }

    public class Transform : Component
    {
        public Vector3 position;
        public Vector3 localPosition;
        public Quaternion rotation = Quaternion.identity;
        public Quaternion localRotation = Quaternion.identity;
        public readonly List<Transform> Children = new List<Transform>();
        private Transform parent;

        public void Translate(Vector3 translation)
        {
            position = position + translation;
        }

        public void Translate(float x, float y, float z, Space relativeTo = Space.Self)
        {
            position = new Vector3(position.x + x, position.y + y, position.z + z);
        }

        public void SetParent(Transform newParent, bool worldPositionStays)
        {
            parent = newParent;
            if (newParent != null && !newParent.Children.Contains(this))
            {
                newParent.Children.Add(this);
            }
        }

        public Transform Find(string childName)
        {
            for (int i = 0; i < Children.Count; i++)
            {
                if (Children[i].gameObject != null && Children[i].gameObject.name == childName)
                {
                    return Children[i];
                }
            }
            return null;
        }
    }

    public sealed class RectTransform : Transform
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 offsetMin;
        public Vector2 offsetMax;
    }

    public class YieldInstruction { }
    public sealed class WaitForSeconds : YieldInstruction
    {
        public float Seconds { get; private set; }
        public WaitForSeconds(float seconds) { Seconds = seconds; }
    }
    public sealed class WaitForSecondsRealtime : YieldInstruction
    {
        public float Seconds { get; private set; }
        public WaitForSecondsRealtime(float seconds) { Seconds = seconds; }
    }

    public sealed class Coroutine
    {
        public IEnumerator Routine;
        public bool Stopped;
    }

    public class MonoBehaviour : Component
    {
        public static bool RunCoroutinesSynchronously = false;
        public readonly List<Coroutine> ActiveCoroutines = new List<Coroutine>();

        public Coroutine StartCoroutine(IEnumerator routine)
        {
            Coroutine c = new Coroutine { Routine = routine };
            ActiveCoroutines.Add(c);
            if (routine != null)
            {
                if (RunCoroutinesSynchronously)
                {
                    while (!c.Stopped && routine.MoveNext())
                    {
                    }
                }
                else
                {
                    routine.MoveNext();
                }
            }
            return c;
        }

        public void StopCoroutine(Coroutine routine)
        {
            if (routine != null)
            {
                routine.Stopped = true;
            }
        }
    }

    public class Collider : Component
    {
        public bool enabled = true;
    }

    public sealed class CapsuleCollider : Collider
    {
        public float height = 2f;
        public float radius = 0.5f;
        public Vector3 center = Vector3.zero;
    }

    public sealed class Collision
    {
        public GameObject gameObject { get; set; }
    }

    public sealed class Rigidbody : Component
    {
        public Vector3 velocity;
        public readonly List<Vector3> AppliedForces = new List<Vector3>();

        public void AddForce(Vector3 force, ForceMode mode = ForceMode.Force)
        {
            AppliedForces.Add(force);
            velocity = velocity + force;
        }
    }

    public sealed class Animator : Component
    {
        public readonly List<string> TriggeredNames = new List<string>();
        public void SetTrigger(string name) { TriggeredNames.Add(name); }
    }

    public static class Physics
    {
        public static readonly List<Collider> OverlapResults = new List<Collider>();

        public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results)
        {
            if (results == null) return 0;
            int count = Math.Min(OverlapResults.Count, results.Length);
            for (int i = 0; i < count; i++)
            {
                results[i] = OverlapResults[i];
            }
            return count;
        }

        public static Collider[] OverlapSphere(Vector3 position, float radius)
        {
            return OverlapResults.ToArray();
        }
    }

    public sealed class Camera : Component
    {
        public static Camera main;
    }

    public sealed class AudioClip : Object
    {
        public AudioClip() { }
        public AudioClip(string name) { this.name = name; }
    }

    public sealed class AudioSource : Component
    {
        public bool playOnAwake;
        public float spatialBlend;
        public bool mute;
        public readonly List<AudioClip> PlayedClips = new List<AudioClip>();

        public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
        {
            PlayedClips.Add(clip);
        }
    }

    public static class AudioListener
    {
        public static float volume = 1f;
    }

    public sealed class Sprite : Object { }

    public static class Resources
    {
        public static readonly Dictionary<string, Object> Assets = new Dictionary<string, Object>();
        public static int LoadCount;

        public static T Load<T>(string path) where T : Object
        {
            LoadCount++;
            Object obj;
            if (Assets.TryGetValue(path, out obj))
            {
                return obj as T;
            }
            return null;
        }
    }

    public static class PlayerPrefs
    {
        private static readonly Dictionary<string, int> ints = new Dictionary<string, int>();
        public static bool ThrowOnAccess;
        public static int SaveCount;

        public static void ClearAll()
        {
            ints.Clear();
            ThrowOnAccess = false;
            SaveCount = 0;
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            if (ThrowOnAccess) throw new InvalidOperationException("Storage disabled");
            int val;
            return ints.TryGetValue(key, out val) ? val : defaultValue;
        }

        public static void SetInt(string key, int value)
        {
            if (ThrowOnAccess) throw new InvalidOperationException("Storage disabled");
            ints[key] = value;
        }

        public static void Save()
        {
            if (ThrowOnAccess) throw new InvalidOperationException("Storage disabled");
            SaveCount++;
        }
    }

    public sealed class Canvas : Component
    {
        public RenderMode renderMode;
        public int sortingOrder;
    }

    public sealed class AsyncOperation
    {
        public bool allowSceneActivation = true;
        public float progress = 1f;
        public bool isDone = true;
    }
}

namespace UnityEngine.UI
{
    public sealed class Text : Component
    {
        public string text = "";
    }

    public sealed class Image : Component
    {
        public enum Type
        {
            Simple = 0
        }

        public Sprite sprite;
        public Type type;
        public Color color = Color.white;
        public bool raycastTarget = true;
    }

    public sealed class GraphicRaycaster : Component { }

    public sealed class UnityEvent
    {
        private readonly List<Action> listeners = new List<Action>();
        public void AddListener(Action call) { if (call != null) listeners.Add(call); }
        public void RemoveListener(Action call) { listeners.Remove(call); }
        public void Invoke()
        {
            for (int i = 0; i < listeners.Count; i++) listeners[i]();
        }
    }

    public sealed class Button : Component
    {
        public readonly UnityEvent onClick = new UnityEvent();
    }
}

namespace UnityEngine.SceneManagement
{
    public static class SceneManager
    {
        public static readonly List<string> LoadedScenes = new List<string>();
        public static Func<string, AsyncOperation> NextAsyncOperationFactory;

        public static void Reset()
        {
            LoadedScenes.Clear();
            NextAsyncOperationFactory = null;
        }

        public static void LoadScene(string sceneName)
        {
            LoadedScenes.Add(sceneName);
        }

        public static AsyncOperation LoadSceneAsync(string sceneName)
        {
            LoadedScenes.Add(sceneName);
            if (NextAsyncOperationFactory != null)
            {
                return NextAsyncOperationFactory(sceneName);
            }
            return new AsyncOperation { progress = 1f, isDone = true };
        }
    }
}

namespace UnityEngine.EventSystems
{
    public sealed class EventSystem
    {
        public static EventSystem current;
        public GameObject LastSelected { get; private set; }
        public void SetSelectedGameObject(GameObject selected) { LastSelected = selected; }
    }

    public class BaseEventData { }

    public sealed class PointerEventData : BaseEventData
    {
        public int pointerId;
    }

    public interface IPointerDownHandler
    {
        void OnPointerDown(PointerEventData eventData);
    }

    public interface IPointerUpHandler
    {
        void OnPointerUp(PointerEventData eventData);
    }

    public interface ICancelHandler
    {
        void OnCancel(BaseEventData eventData);
    }
}
