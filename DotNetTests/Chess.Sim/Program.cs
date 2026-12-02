using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Board;

namespace ChessSim
{
    public static class Program
    {
        // "game" = the shipped rules. Add candidate variants next to it when experimenting.
        private static readonly string[] DEFAULT_VARIANTS = {
            "game", "game-hpadd1", "game-php6",
        };

        public static int Main(string[] args)
        {
            int games = 30, seed = 1;
            bool trace = false;
            List<string> names = DEFAULT_VARIANTS.ToList();
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--games": games = int.Parse(args[++i]); break;
                    case "--seed": seed = int.Parse(args[++i]); break;
                    case "--trace": trace = true; break;
                    case "--variants": names = args[++i].Split(',').ToList(); break;
                    case "--help":
                        Console.WriteLine("Chess.Sim [--games N per enemy and policy] [--seed S] [--variants 4x7,5x5-noloss-zone2,...]");
                        Console.WriteLine("Variant: WxH followed by any of -straight -lane -zone2 -trade -wait -noloss -php7 -ehp8");
                        return 0;
                }
            }

            GameData data = GameData.load();
            Console.WriteLine($"Starter deck: {data.starter_deck.Count} piece cards. Enemies: {string.Join(", ", data.enemies.Select(e => $"{e.name}(cards {e.deck.Count}, hp {e.hp})"))}");
            Console.WriteLine();

            Stopwatch watch = Stopwatch.StartNew();
            List<(Variant variant, Report report)> results = new();
            foreach (string name in names)
            {
                Variant variant = Variant.parse(name);
                results.Add((variant, run_variant(variant, data, games, seed, trace)));
            }

            Console.WriteLine(Report.summary_table(results));
            Console.WriteLine(run_table(names, data, games, seed));
            Console.WriteLine(Report.stage_table(results, data));
            Console.WriteLine($"_{games} games per enemy and policy, seed {seed}, {watch.Elapsed.TotalSeconds:F0}s._");
            return 0;
        }

        private static Report run_variant(Variant variant, GameData data, int games, int seed, bool trace)
        {
            Report report = new(data.enemies.Count);
            for (int e = 0; e < data.enemies.Count; e++)
            {
                for (int g = 0; g < games; g++)
                {
                    int s = seed * 100003 + e * 1009 + g;
                    UnityEngine_seed(s);
                    var smart_match = new Match(variant, data.starter_deck, data.enemies[e].deck,
                        new LookaheadPolicy(new Random(s)), new LookaheadPolicy(new Random(s + 1)), data.enemies[e].hp) { trace = trace && g == 0 };
                    var smart = smart_match.run();
                    foreach (string example in smart.forced_examples)
                        Console.WriteLine($"[{variant.name} vs {data.enemies[e].name}] forced damage at {example}");
                    report.add_smart(e, smart);

                    UnityEngine_seed(s + 7);
                    var rand = new Match(variant, data.starter_deck, data.enemies[e].deck,
                        new RandomPolicy(new Random(s + 2)), new LookaheadPolicy(new Random(s + 3)), data.enemies[e].hp).run();
                    report.add_random(e, rand);

                    UnityEngine_seed(s + 11);
                    var arrow = new Match(variant, data.starter_deck, data.enemies[e].deck,
                        new ArrowPolicy(new Random(s + 4)), new LookaheadPolicy(new Random(s + 5)), data.enemies[e].hp).run();
                    report.add_arrow(e, arrow);
                }
            }
            return report;
        }

        // Whole runs: the five stages in order, the player's HP carried over, +RUN_HEAL HP between stages
        // (roughly a heart from the shop). Spells and new cards from the shop are not modelled.
        private const int RUN_HEAL = 1;

        private static string run_table(List<string> names, GameData data, int games, int seed)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"런 승률 (5스테이지 연속, HP 이월, 스테이지 사이 +{RUN_HEAL} HP, 주문/상점 카드 없음)");
            sb.AppendLine();
            sb.AppendLine("| 변형 | 플레이어 | 런 승률 | 평균 도달 스테이지 | 스테이지별 탈락 |");
            sb.AppendLine("|---|---|---|---|---|");
            foreach (string name in names)
            {
                Variant variant = Variant.parse(name);
                foreach (string policy in new[] { "영리", "화살표", "무작위" })
                {
                    int wins = 0, reached = 0;
                    int[] lost_at = new int[data.enemies.Count];
                    for (int g = 0; g < games * 2; g++)
                    {
                        int hp = variant.player_hp;
                        int stage = 0;
                        for (; stage < data.enemies.Count; stage++)
                        {
                            int s = seed * 7919 + g * 31 + stage;
                            UnityEngine_seed(s);
                            IPolicy white = policy == "영리" ? new LookaheadPolicy(new Random(s))
                                : policy == "화살표" ? new ArrowPolicy(new Random(s))
                                : new RandomPolicy(new Random(s));
                            var match = new Match(variant, data.starter_deck, data.enemies[stage].deck,
                                white, new LookaheadPolicy(new Random(s + 1)), data.enemies[stage].hp, hp);
                            var stats = match.run();
                            hp = match.player(Team.WHITE).hp;
                            if (!stats.white_won || hp <= 0)
                                break;
                            hp = Math.Min(variant.player_hp, hp + RUN_HEAL);
                        }
                        reached += Math.Min(stage + 1, data.enemies.Count);
                        if (stage >= data.enemies.Count) wins++;
                        else lost_at[stage]++;
                    }
                    int n = games * 2;
                    sb.AppendLine($"| {variant.name} | {policy} | {wins * 100 / n}% | {(double)reached / n:F1} | {string.Join(" / ", lost_at.Select(x => $"{x * 100 / n}%"))} |");
                }
            }
            return sb.ToString();
        }

        // Card shuffles use the game's shared random.
        private static void UnityEngine_seed(int seed) => Locator.random = new Random(seed);
    }

    public class Report
    {
        private readonly List<MatchStats>[] smart, random, arrow;

        public Report(int enemies)
        {
            smart = Enumerable.Range(0, enemies).Select(_ => new List<MatchStats>()).ToArray();
            random = Enumerable.Range(0, enemies).Select(_ => new List<MatchStats>()).ToArray();
            arrow = Enumerable.Range(0, enemies).Select(_ => new List<MatchStats>()).ToArray();
        }

        public void add_arrow(int enemy, MatchStats stats) => arrow[enemy].Add(stats);

        public void add_smart(int enemy, MatchStats stats) => smart[enemy].Add(stats);
        public void add_random(int enemy, MatchStats stats) => random[enemy].Add(stats);

        private IEnumerable<MatchStats> all_smart => smart.SelectMany(x => x);
        private IEnumerable<MatchStats> all_random => random.SelectMany(x => x);

        private static double ratio(double a, double b) => b == 0 ? double.NaN : a / b;
        private static string pct(double v) => double.IsNaN(v) ? "-" : $"{v * 100:F0}%";

        public static string summary_table(List<(Variant variant, Report report)> results)
        {
            StringBuilder sb = new();
            sb.AppendLine("| 변형 | 승률(영리) | 승률(화살표) | 승률(무작위) | 선택의 무게(스테이지) | 의미 있는 선택 | 기물 예측 | 턴 예측 | 억울한 피해 | 판 위 기물 | 튕김/이동 | 연쇄 턴 | 턴 수 | HP 손실 |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var (variant, r) in results)
            {
                var s = r.all_smart.ToList();
                var rnd = r.all_random.ToList();
                double win = s.Average(x => x.white_won ? 1.0 : 0.0);
                double rwin = rnd.Average(x => x.white_won ? 1.0 : 0.0);
                double awin = r.arrow.SelectMany(x => x).Average(x => x.white_won ? 1.0 : 0.0);
                sb.AppendLine(string.Join(" | ", new[] {
                    "| " + variant.name,
                    pct(win),
                    pct(awin),
                    pct(rwin),
                    $"{(win - rwin) * 100:F0}%p",
                    pct(ratio(s.Sum(x => x.meaningful_decisions), s.Sum(x => x.white_decisions))),
                    pct(ratio(s.Sum(x => x.correct_pieces), s.Sum(x => x.predicted_pieces))),
                    pct(ratio(s.Sum(x => x.correct_turns), s.Sum(x => x.predicted_turns))),
                    pct(ratio(s.Sum(x => x.forced_damage_turns), s.Sum(x => x.white_damage_turns))),
                    $"{ratio(s.Sum(x => x.pieces_on_board), s.Sum(x => x.piece_samples)):F1}",
                    $"{ratio(s.Sum(x => x.bounces), s.Sum(x => x.moves)):F2}",
                    pct(ratio(s.Sum(x => x.chains), s.Sum(x => x.predicted_turns))),
                    $"{s.Average(x => x.turns):F1}",
                    $"{s.Average(x => x.white_hp_lost):F1} |",
                }));
            }
            return sb.ToString();
        }

        public static string stage_table(List<(Variant variant, Report report)> results, GameData data)
        {
            StringBuilder sb = new();
            sb.AppendLine("스테이지별 승률: 영리 / 화살표 (매 스테이지 HP 가득)");
            sb.AppendLine();
            sb.AppendLine("| 변형 | " + string.Join(" | ", data.enemies.Select((e, i) => $"{i + 1}.{e.name}")) + " |");
            sb.AppendLine("|---|" + string.Concat(data.enemies.Select(_ => "---|")));
            foreach (var (variant, r) in results)
                sb.AppendLine($"| {variant.name} | " + string.Join(" | ", r.smart.Select((x, i) => pct(x.Average(m => m.white_won ? 1.0 : 0.0)) + " / " + pct(r.arrow[i].Average(m => m.white_won ? 1.0 : 0.0)))) + " |");
            return sb.ToString();
        }
    }
}
