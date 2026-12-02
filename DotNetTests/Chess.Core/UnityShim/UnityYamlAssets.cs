// Loads ScriptableObject assets straight from the project's Unity YAML files,
// so that tests use the real game data (pieces, effects, spells, rules).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using YamlDotNet.Serialization;

namespace UnityEngine
{
    internal static class UnityYamlAssets
    {
        private static readonly Lazy<string> project_root = new(find_project_root);
        private static readonly Lazy<Dictionary<string, string>> asset_paths = new(() => map_guids("*.asset.meta"));
        private static readonly Lazy<Dictionary<string, string>> script_names = new(() =>
            map_guids("*.cs.meta").ToDictionary(x => x.Key, x => Path.GetFileNameWithoutExtension(x.Value)));
        private static readonly Dictionary<string, Object> cache = new();
        private static readonly IDeserializer deserializer = new DeserializerBuilder().Build();

        private static string resources_dir => Path.Combine(project_root.Value, "Assets", "Resources");

        public static T load<T>(string path) where T : Object
        {
            string file = Path.Combine(resources_dir, path + ".asset");
            return File.Exists(file) ? load_file(file, typeof(T)) as T : null;
        }

        public static T[] load_all<T>(string path) where T : Object
        {
            string dir = Path.Combine(resources_dir, path);
            if (!Directory.Exists(dir))
                return Array.Empty<T>();

            return Directory.EnumerateFiles(dir, "*.asset", SearchOption.AllDirectories)
                    .OrderBy(file => file, StringComparer.Ordinal)
                    .Where(file => is_script_of(file, typeof(T)))
                    .Select(file => load_file(file, typeof(T)) as T)
                    .Where(asset => asset is not null)
                    .ToArray();
        }

        private static Object load_file(string file, Type type)
        {
            string key = Path.GetFullPath(file);
            if (cache.TryGetValue(key, out Object cached))
                return cached;

            var fields = read_mono_behaviour(file);
            if (fields is null || !typeof(Object).IsAssignableFrom(type) || type.IsAbstract)
                return null;

            Object asset = (Object)Activator.CreateInstance(type);
            cache[key] = asset;
            asset.name = fields.TryGetValue("m_Name", out object name) ? name as string : Path.GetFileNameWithoutExtension(file);
            populate(asset, fields);
            return asset;
        }

        private static bool is_script_of(string file, Type type)
        {
            var fields = read_mono_behaviour(file);
            if (fields is null)
                return false;
            if (!(fields.TryGetValue("m_Script", out object script) && script is IDictionary reference))
                return true;

            string guid = reference["guid"] as string;
            if (guid is null || !script_names.Value.TryGetValue(guid, out string class_name))
                return true;

            for (Type t = type; t is not null; t = t.BaseType)
                if (t.Name == class_name)
                    return true;
            // The asset may hold a subclass of the requested type.
            return type.Assembly.GetTypes().Any(t => t.Name == class_name && type.IsAssignableFrom(t));
        }

        private static Dictionary<object, object> read_mono_behaviour(string file)
        {
            // Unity YAML uses tags and custom directives; strip them to get plain YAML.
            var lines = File.ReadAllLines(file)
                    .Where(line => !line.StartsWith("%"))
                    .Select(line => line.StartsWith("--- ") ? "---" : line);
            var document = deserializer.Deserialize<Dictionary<object, object>>(string.Join("\n", lines));
            return document is not null && document.TryGetValue("MonoBehaviour", out object mono) ? mono as Dictionary<object, object> : null;
        }

        private static void populate(object target, IDictionary fields)
        {
            const BindingFlags FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            for (Type type = target.GetType(); type is not null && type != typeof(Object); type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(FLAGS | BindingFlags.DeclaredOnly))
                {
                    if (!field.IsPublic && field.GetCustomAttribute<SerializeField>() is null)
                        continue;
                    if (fields.Contains(field.Name))
                        field.SetValue(target, convert(fields[field.Name], field.FieldType));
                }
            }
        }

        private static object convert(object value, Type type)
        {
            if (type == typeof(string))
                return value as string ?? "";
            if (value is null)
                return type.IsValueType ? Activator.CreateInstance(type) : null;

            if (type == typeof(int))
                return int.Parse((string)value, CultureInfo.InvariantCulture);
            if (type == typeof(float))
                return float.Parse((string)value, CultureInfo.InvariantCulture);
            if (type == typeof(bool))
                return (string)value == "1" || ((string)value).Equals("true", StringComparison.OrdinalIgnoreCase);
            if (type.IsEnum)
                return Enum.ToObject(type, int.Parse((string)value, CultureInfo.InvariantCulture));
            if (type == typeof(Vector2Int)) {
                var map = (IDictionary)value;
                return new Vector2Int((int)convert(map["x"], typeof(int)), (int)convert(map["y"], typeof(int)));
            }
            if (typeof(Object).IsAssignableFrom(type))
                return resolve_reference((IDictionary)value, type);
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)) {
                Type item_type = type.GetGenericArguments()[0];
                IList list = (IList)Activator.CreateInstance(type);
                if (value is IList items)
                    foreach (object item in items)
                        list.Add(convert(item, item_type));
                return list;
            }
            if (value is IDictionary nested) {
                object instance = FormatterServices.GetUninitializedObject(type);
                populate(instance, nested);
                return instance;
            }
            throw new NotSupportedException($"Cannot read '{value}' as {type}.");
        }

        private static Object resolve_reference(IDictionary reference, Type type)
        {
            string guid = reference.Contains("guid") ? reference["guid"] as string : null;
            if (guid is null || !asset_paths.Value.TryGetValue(guid, out string file))
                return null;
            // Only ScriptableObject assets are loaded; textures and sprites stay null.
            return file.EndsWith(".asset") ? load_file(file, type) : null;
        }

        private static Dictionary<string, string> map_guids(string pattern)
        {
            Dictionary<string, string> guids = new();
            foreach (string meta in Directory.EnumerateFiles(Path.Combine(project_root.Value, "Assets"), pattern, SearchOption.AllDirectories))
            {
                Match match = Regex.Match(File.ReadAllText(meta), @"^guid: (\w+)", RegexOptions.Multiline);
                if (match.Success)
                    guids[match.Groups[1].Value] = meta.Substring(0, meta.Length - ".meta".Length);
            }
            return guids;
        }

        private static string find_project_root()
        {
            string from_env = Environment.GetEnvironmentVariable("CHESS_PROJECT_ROOT");
            if (!string.IsNullOrEmpty(from_env))
                return from_env;

            foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
                for (DirectoryInfo dir = new(start); dir is not null; dir = dir.Parent)
                    if (Directory.Exists(Path.Combine(dir.FullName, "Assets")) && Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings")))
                        return dir.FullName;

            throw new DirectoryNotFoundException("Unity project root not found. Set CHESS_PROJECT_ROOT.");
        }
    }
}
