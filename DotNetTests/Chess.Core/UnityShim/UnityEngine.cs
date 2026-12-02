// Minimal stand-ins for the UnityEngine API used by the game rules, so that they compile and run
// on plain .NET. Only what the rules need is implemented, with Unity's semantics.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
        public override string ToString() => name;
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>() where T : ScriptableObject, new() => new T();
    }

    public class Sprite : Object { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string fileName { get; set; }
        public string menuName { get; set; }
        public int order { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    public enum LogType
    {
        Error = 0,
        Assert = 1,
        Warning = 2,
        Log = 3,
        Exception = 4,
    }

    public static class Debug
    {
        public static event Action<LogType, string> on_log;

        public static void Log(object message) => write(LogType.Log, message?.ToString());
        public static void LogWarning(object message) => write(LogType.Warning, message?.ToString());
        public static void LogError(object message) => write(LogType.Error, message?.ToString());
        public static void LogException(Exception exception) =>
            write(LogType.Exception, $"{exception.GetType().Name}: {exception.Message}");

        private static void write(LogType type, string message)
        {
            Console.WriteLine($"[{type}] {message}");
            on_log?.Invoke(type, message ?? "");
        }
    }

    public static class Mathf
    {
        public static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
        public static float Clamp(float value, float min, float max) => value < min ? min : value > max ? max : value;
        public static int Max(int a, int b) => a > b ? a : b;
        public static float Max(float a, float b) => a > b ? a : b;
        public static int Min(int a, int b) => a < b ? a : b;
        public static float Min(float a, float b) => a < b ? a : b;
        public static int Abs(int value) => Math.Abs(value);
        public static float Abs(float value) => Math.Abs(value);
    }

    public struct Vector2Int : IEquatable<Vector2Int>
    {
        public int x;
        public int y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2Int zero => new(0, 0);
        public static Vector2Int one => new(1, 1);
        public static Vector2Int up => new(0, 1);
        public static Vector2Int down => new(0, -1);
        public static Vector2Int left => new(-1, 0);
        public static Vector2Int right => new(1, 0);

        public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new(a.x + b.x, a.y + b.y);
        public static Vector2Int operator -(Vector2Int a, Vector2Int b) => new(a.x - b.x, a.y - b.y);
        public static Vector2Int operator -(Vector2Int a) => new(-a.x, -a.y);
        public static Vector2Int operator *(Vector2Int a, int b) => new(a.x * b, a.y * b);
        public static Vector2Int operator *(int a, Vector2Int b) => new(a * b.x, a * b.y);
        public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);

        public bool Equals(Vector2Int other) => this == other;
        public override bool Equals(object obj) => obj is Vector2Int other && this == other;
        public override int GetHashCode() => HashCode.Combine(x, y);
        public override string ToString() => $"({x}, {y})";
    }

    public static class Resources
    {
        // Paths are relative to Assets/Resources, without extension, as in Unity.
        public static T Load<T>(string path) where T : Object => UnityYamlAssets.load<T>(path);
        public static T[] LoadAll<T>(string path) where T : Object => UnityYamlAssets.load_all<T>(path);
    }
}

namespace UnityEngine.TestTools
{
    using System.Text.RegularExpressions;

    // Mirrors the Unity Test Runner: unexpected error/exception logs fail a test,
    // and every LogAssert.Expect must be met.
    public static class LogAssert
    {
        private static readonly List<(LogType type, Regex message)> expected = new();
        private static readonly List<string> unexpected = new();
        private static bool is_subscribed = false;

        public static void Expect(LogType type, Regex message) => expected.Add((type, message));
        public static void Expect(LogType type, string message) =>
            expected.Add((type, new Regex("^" + Regex.Escape(message) + "$")));

        public static void begin_test()
        {
            if (!is_subscribed) {
                Debug.on_log += on_log;
                is_subscribed = true;
            }
            expected.Clear();
            unexpected.Clear();
        }

        public static List<string> end_test()
        {
            List<string> problems = new(unexpected);
            foreach (var (type, message) in expected)
                problems.Add($"Expected log was not received: [{type}] {message}");
            expected.Clear();
            unexpected.Clear();
            return problems;
        }

        private static void on_log(LogType type, string message)
        {
            int idx = expected.FindIndex(x => x.type == type && x.message.IsMatch(message));
            if (idx >= 0) {
                expected.RemoveAt(idx);
                return;
            }
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                unexpected.Add($"Unexpected log: [{type}] {message}");
        }
    }
}
