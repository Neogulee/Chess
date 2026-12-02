using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Board;
using Board.PieceEffect;
using UnityEngine;
using RegexMatch = System.Text.RegularExpressions.Match;

namespace ChessSim
{
    // The real game data: the starter deck and the stage enemies, read from InitScene and the assets.
    public class GameData
    {
        public List<PieceCardData> starter_deck = new();
        public List<(string name, List<PieceCardData> deck, int hp)> enemies = new();

        private readonly Dictionary<string, string> resource_paths = new();

        public static GameData load()
        {
            GameData data = new();
            string root = find_root();
            data.map_resources(root);

            string scene = File.ReadAllText(Path.Combine(root, "Assets", "Scenes", "InitScene.unity"));
            data.starter_deck = data.read_deck_block(scene, "  deck:");
            foreach (string guid in read_guid_list(scene, "  <enemies>k__BackingField:"))
            {
                EnemyInfo enemy = data.load<EnemyInfo>(guid);
                data.enemies.Add((enemy.name, enemy.deck, enemy.hp));
            }
            return data;
        }

        public T load<T>(string guid) where T : UnityEngine.Object
        {
            return resource_paths.TryGetValue(guid, out string path) ? Resources.Load<T>(path) : null;
        }

        // Spell cards are left out: the AI players only place pieces.
        private List<PieceCardData> read_deck_block(string scene, string header)
        {
            List<PieceCardData> deck = new();
            int start = scene.IndexOf("\n" + header + "\n", StringComparison.Ordinal);
            if (start < 0)
                return deck;

            PieceInfo info = null;
            List<PieceEffectInfo> effects = null;
            foreach (string line in scene.Substring(start + header.Length + 2).Split('\n'))
            {
                if (!line.StartsWith("  - ") && !line.StartsWith("    "))
                    break;
                string guid = Regex.Match(line, @"guid: (\w+)").Groups[1].Value;
                if (line.StartsWith("  - info:"))
                {
                    if (info != null)
                        deck.Add(new PieceCardData(info, effects));
                    info = load<PieceInfo>(guid);
                    effects = new List<PieceEffectInfo>();
                }
                else if (line.StartsWith("    - ") && guid.Length > 0)
                {
                    effects.Add(load<PieceEffectInfo>(guid));
                }
            }
            if (info != null)
                deck.Add(new PieceCardData(info, effects));
            return deck;
        }

        private static List<string> read_guid_list(string scene, string header)
        {
            int start = scene.IndexOf(header, StringComparison.Ordinal);
            List<string> guids = new();
            if (start < 0)
                return guids;
            foreach (string line in scene.Substring(start + header.Length).TrimStart('\n', '\r').Split('\n'))
            {
                if (!line.StartsWith("  - "))
                    break;
                guids.Add(Regex.Match(line, @"guid: (\w+)").Groups[1].Value);
            }
            return guids;
        }

        private void map_resources(string root)
        {
            string resources = Path.Combine(root, "Assets", "Resources");
            foreach (string meta in Directory.EnumerateFiles(resources, "*.asset.meta", SearchOption.AllDirectories))
            {
                RegexMatch match = Regex.Match(File.ReadAllText(meta), @"^guid: (\w+)", RegexOptions.Multiline);
                if (!match.Success)
                    continue;
                string asset = meta.Substring(0, meta.Length - ".asset.meta".Length);
                resource_paths[match.Groups[1].Value] = Path.GetRelativePath(resources, asset).Replace('\\', '/');
            }
        }

        private static string find_root()
        {
            for (DirectoryInfo dir = new(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
                if (Directory.Exists(Path.Combine(dir.FullName, "Assets")) && Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings")))
                    return dir.FullName;
            for (DirectoryInfo dir = new(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
                if (Directory.Exists(Path.Combine(dir.FullName, "Assets")) && Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings")))
                    return dir.FullName;
            throw new DirectoryNotFoundException("Unity project root not found.");
        }
    }
}
