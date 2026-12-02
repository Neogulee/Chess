using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;

namespace ChessSim
{
    public class Variant
    {
        public string name;
        public int width = 4, height = 7;
        public BoardRules rules = BoardRules.standard;
        public int player_hp = 5, enemy_hp = 10, initial_hand = 3;
        // The enemy loses 1 HP whenever one of its pieces is destroyed (current game rule).
        public bool enemy_piece_loss_damage = true;
        // Use each enemy's own HP (EnemyInfo.hp) instead of enemy_hp.
        public bool use_enemy_data_hp = false;
        public int enemy_hp_add = 0;

        public override string ToString() => name;

        // "WxH" or "game" followed by any of: -hpadd1 -hpsub1 -straight -lane -zone2 -trade -wait -noloss -php7 -ehp8
        public static Variant parse(string spec)
        {
            Variant v = new() { name = spec, rules = BoardRules.standard };
            string[] parts = spec.Split('-');
            if (parts[0] == "game")
            {
                // The rules the game currently ships with (Board.GameRules) and the enemies' own HP.
                v.width = GameRules.BOARD_WIDTH;
                v.height = GameRules.BOARD_HEIGHT;
                v.rules = GameRules.board_rules;
                v.enemy_piece_loss_damage = GameRules.PIECE_LOSS_COSTS_HP;
                v.use_enemy_data_hp = true;
                v.player_hp = GameRules.PLAYER_HP;
            }
            else
            {
                string[] size = parts[0].Split('x');
                v.width = int.Parse(size[0]);
                v.height = int.Parse(size[1]);
            }
            foreach (string part in parts.Skip(1))
            {
                if (part == "bounce") v.rules.wall = WallMode.BOUNCE;
                else if (part == "straight") v.rules.wall = WallMode.STRAIGHT;
                else if (part == "lane") v.rules.movement = MovementMode.LANE;
                else if (part.StartsWith("zone")) v.rules.placement_ranks = int.Parse(part.Substring(4));
                else if (part == "noloss") v.enemy_piece_loss_damage = false;
                else if (part == "trade") v.rules.collision = CollisionMode.TRADE;
                else if (part == "wait") v.rules.fresh_pieces_wait = true;
                else if (part.StartsWith("php")) v.player_hp = int.Parse(part.Substring(3));
                else if (part.StartsWith("ehp")) v.enemy_hp = int.Parse(part.Substring(3));
                else if (part.StartsWith("hpadd")) v.enemy_hp_add = int.Parse(part.Substring(5));
                else if (part.StartsWith("hpsub")) v.enemy_hp_add = -int.Parse(part.Substring(5));
                else throw new ArgumentException($"Unknown variant option '{part}' in '{spec}'.");
            }
            return v;
        }
    }

    public readonly struct Choice
    {
        public readonly PieceCard card;
        public readonly Vector2Int pos;
        public Choice(PieceCard card, Vector2Int pos) { this.card = card; this.pos = pos; }
    }

    // Everything measured in one match.
    public class MatchStats
    {
        public bool white_won;
        public int turns;
        public int white_hp_lost;
        public int piece_samples, pieces_on_board;      // board population at turn starts
        public int predicted_pieces, correct_pieces;    // per moving piece
        public int predicted_turns, correct_turns;      // whole turns (all moving pieces right)
        public int moves, bounces;
        public int white_decisions, meaningful_decisions;
        public int white_damage_turns, forced_damage_turns;
        public int chains;
        public List<string> forced_examples = new();                              // resolves where a piece destroyed 2+ pieces or a destroyed piece's death changed another piece's outcome
    }

    // One stage: the player (WHITE) against an enemy deck (BLACK), with the real rules of the game.
    public class Match
    {
        private const int MAX_TURNS = 80;

        public readonly IBoard board;
        public readonly SystemManager system_manager;
        public readonly StageState stage_state;
        public readonly StageRuleManager rule_manager = new();
        public readonly Dictionary<Team, CardManager> cards = new();
        public readonly Dictionary<Team, IPolicy> policies = new();
        public readonly MatchStats stats = new();

        private readonly PieceSystem piece_system;
        private readonly Dictionary<Piece, PieceDestructionType> destroyed = new();

        public Match(Variant variant, List<PieceCardData> white_deck, List<PieceCardData> black_deck, IPolicy white, IPolicy black, int enemy_data_hp = 0, int white_start_hp = 0)
        {
            board = new Board.Board(variant.width, variant.height, variant.rules.clone());
            system_manager = new SystemManager(board);
            CardFactory factory = new();
            cards[Team.WHITE] = new CardManager(white_deck.Select(d => factory.create(d)).ToList());
            cards[Team.BLACK] = new CardManager(black_deck.Select(d => factory.create(d)).ToList());
            stage_state = new StageState(
                board,
                new Dictionary<Team, IPlayer> {
                    { Team.WHITE, white_start_hp > 0 ? new Player(Team.WHITE, variant.player_hp, white_start_hp) : new Player(Team.WHITE, variant.player_hp) },
                    { Team.BLACK, new Player(Team.BLACK, (variant.use_enemy_data_hp && enemy_data_hp > 0 ? enemy_data_hp : variant.enemy_hp) + variant.enemy_hp_add) },
                },
                new Dictionary<Team, ICardManager> { { Team.WHITE, cards[Team.WHITE] }, { Team.BLACK, cards[Team.BLACK] } },
                new EventManager()
            );
            StageEventBridge.connect(system_manager, stage_state);
            if (variant.enemy_piece_loss_damage)
                rule_manager.add(new DamageOnPieceDestroyedRule(), stage_state, Team.BLACK);
            piece_system = system_manager.get_system<PieceSystem>();
            piece_system.on_piece_destroyed += (piece, type) => destroyed[piece] = type;
            policies[Team.WHITE] = white;
            policies[Team.BLACK] = black;
            cards[Team.WHITE].draw(variant.initial_hand);
        }

        public bool trace = false;

        public IPlayer player(Team team) => stage_state.get_player(team);

        public static string card_name(PieceCard card)
        {
            string name = card.piece_info.name.Substring(0, 1);
            return card.piece_effects.Count == 0 ? name : name + "+" + string.Join("+", card.piece_effects.Where(e => e != null).Select(e => e.name.Replace("Effect", "")));
        }

        // Rows from the enemy side down. Uppercase: player (WHITE), lowercase: enemy. '>' or '<' marks the facing of sideways movers, '*' effects.
        public string render()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"  HP player {player(Team.WHITE).hp}, enemy {player(Team.BLACK).hp}");
            for (int y = board.height - 1; y >= 0; y--)
            {
                sb.Append("  " + y + " ");
                for (int x = 0; x < board.width; x++)
                {
                    Piece p = board.get_entity(new Vector2Int(x, y))?.get_component<Piece>();
                    if (p == null) { sb.Append(" . "); continue; }
                    string c = p.info.name.Substring(0, 1);
                    c = p.team == Team.WHITE ? c.ToUpper() : c.ToLower();
                    sb.Append(c + (p.info.moves.Any(m => m.x != 0) ? (p.is_flipped ? "<" : ">") : " ") + (p.effects.Count > 0 ? "*" : " "));
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
        public bool is_over => player(Team.WHITE).is_depleted || player(Team.BLACK).is_depleted;

        public IReadOnlyList<Vector2Int> placable(Team team, PieceCard card)
        {
            return system_manager.get_system<PlacementSystem>().get_placable_pos(board, team, card.piece_effects);
        }

        public IEnumerable<Choice> choices(Team team)
        {
            foreach (PieceCard card in cards[team].hand.OfType<PieceCard>())
                foreach (Vector2Int pos in placable(team, card))
                    yield return new Choice(card, pos);
        }

        public MatchStats run()
        {
            Team team = Team.WHITE;
            int white_hp_before_black = player(Team.WHITE).hp;
            bool forced_pending = false;

            while (!is_over && stats.turns < MAX_TURNS)
            {
                stats.turns++;
                ITurnState turn_state = new TurnState(team, 1);
                system_manager.start_turn(stage_state, turn_state);
                stage_state.events.notify(new StartTurnEvent(turn_state));

                stats.piece_samples++;
                stats.pieces_on_board += board.get_entities<Piece>().Count();

                cards[team].draw();
                Decision decision = policies[team].choose(this, team);
                if (team == Team.WHITE && decision.option_count > 1)
                {
                    stats.white_decisions++;
                    if (decision.score_range >= 5.0f)
                        stats.meaningful_decisions++;
                }
                if (team == Team.WHITE)
                {
                    forced_pending = decision.forced_damage;
                    if (forced_pending && trace && stats.forced_examples.Count < 2)
                        stats.forced_examples.Add($"turn {stats.turns}, hand: {string.Join(",", cards[team].hand.OfType<PieceCard>().Select(card_name))}\n{render()}");
                }

                if (decision.choice is Choice choice)
                {
                    cards[team].remove_from_hand(choice.card);
                    system_manager.piece_factory.create(choice.card.piece_info, choice.pos, team, choice.card.piece_effects);
                }

                if (team == Team.BLACK)
                    white_hp_before_black = player(Team.WHITE).hp;
                resolve(team, turn_state);

                if (team == Team.BLACK && player(Team.WHITE).hp < white_hp_before_black)
                {
                    stats.white_damage_turns++;
                    if (forced_pending)
                        stats.forced_damage_turns++;
                }
                team = team.get_opponent();
            }

            stats.white_won = player(Team.BLACK).is_depleted && !player(Team.WHITE).is_depleted;
            stats.white_hp_lost = player(Team.WHITE).max_hp - Math.Max(0, player(Team.WHITE).hp);
            return stats;
        }

        // Ends the turn of the team and compares each piece's outcome with its arrow (single-piece prediction).
        private void resolve(Team team, ITurnState turn_state)
        {
            var moving = board.get_entities<Piece>()
                .Select(e => (entity: e, piece: e.get_component<Piece>()))
                .Where(x => x.piece.team == team && !x.piece.is_destroyed)
                .Select(x => (x.entity, x.piece, predicted: piece_system.predict_destination(board, x.entity), flipped: x.piece.is_flipped))
                .ToList();
            // In trades, an arrow ending on an enemy means both pieces fall.
            var predicted_trades = moving
                .Where(m => board.rules.collision == CollisionMode.TRADE)
                .Where(m => board.get_entity(m.predicted) is IEntity o && o != m.entity && o.get_component<Piece>()?.team == team.get_opponent())
                .Select(m => m.piece)
                .ToHashSet();
            destroyed.Clear();

            turn_state.phase = TurnPhase.RESOLVING;
            system_manager.end_turn(stage_state, turn_state);

            if (moving.Count == 0)
                return;

            bool all_right = true;
            int deaths = destroyed.Count(kv => kv.Value == PieceDestructionType.DEFAULT);
            foreach (var m in moving)
            {
                stats.moves++;
                bool predicted_reach = board.is_back_rank(team.get_opponent(), m.predicted.y);
                bool right;
                if (destroyed.TryGetValue(m.piece, out PieceDestructionType type))
                    right = type == PieceDestructionType.REACHED ? predicted_reach : predicted_trades.Contains(m.piece);
                else
                    right = m.entity.transform.pos == m.predicted && !predicted_trades.Contains(m.piece);
                if (!m.piece.is_destroyed && m.piece.is_flipped != m.flipped)
                    stats.bounces++;

                stats.predicted_pieces++;
                if (right) stats.correct_pieces++;
                else all_right = false;
            }
            stats.predicted_turns++;
            if (all_right) stats.correct_turns++;
            if (deaths >= 2) stats.chains++;
        }
    }
}
