using System.Collections.Generic;
using Board;
using Board.PieceEffect;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    // A stage built from the real systems, players and rules, without any views.
    public class TestStage
    {
        public readonly IBoard board;
        public readonly SystemManager system_manager;
        public readonly StageState stage_state;
        public readonly Player white, black;
        public readonly EventManager events = new();
        public readonly StageRuleManager rules = new();

        public PieceSystem piece_system => system_manager.get_system<PieceSystem>();

        public TestStage(
                int white_hp = 5,
                int black_hp = 10,
                ICardManager white_cards = null,
                ICardManager black_cards = null,
                BoardRules rules = null)
        {
            board = new global::Board.Board(global::Board.Board.DEFAULT_WIDTH, global::Board.Board.DEFAULT_HEIGHT, rules);
            system_manager = new SystemManager(board);
            white = new Player(Team.WHITE, white_hp);
            black = new Player(Team.BLACK, black_hp);
            stage_state = new StageState(
                board,
                new Dictionary<Team, IPlayer> { { Team.WHITE, white }, { Team.BLACK, black } },
                new Dictionary<Team, ICardManager> {
                    { Team.WHITE, white_cards ?? NullCardManager.instance },
                    { Team.BLACK, black_cards ?? NullCardManager.instance },
                },
                events
            );
            StageEventBridge.connect(system_manager, stage_state);
        }

        // The rule of the real game: the enemy (BLACK) loses HP when its pieces are destroyed.
        public TestStage with_piece_loss_rule()
        {
            rules.add(new DamageOnPieceDestroyedRule(), stage_state, Team.BLACK);
            return this;
        }

        public static PieceInfo piece_info(string name)
        {
            PieceInfo info = Resources.Load<PieceInfo>("Infos/Pieces/" + name);
            Assert.IsNotNull(info, $"Missing piece info '{name}'.");
            return info;
        }

        public static PieceEffectInfo effect<T>() where T : IPieceEffect
        {
            PieceEffectInfo info = PieceEffectPool.get_info<T>();
            Assert.IsNotNull(info, $"Missing effect info for {typeof(T).Name}.");
            return info;
        }

        public IEntity place(string piece_name, int x, int y, Team team, params PieceEffectInfo[] effects)
        {
            system_manager.start_turn(stage_state, new TurnState(team, 1));
            return system_manager.piece_factory.create(piece_info(piece_name), new Vector2Int(x, y), team, effects);
        }

        // Moves the pieces of the team, as at the end of its turn.
        public void end_turn(Team team)
        {
            ITurnState turn_state = new TurnState(team, 0) { phase = TurnPhase.RESOLVING };
            system_manager.start_turn(stage_state, turn_state);
            system_manager.end_turn(stage_state, turn_state);
        }

        public Piece piece_at(int x, int y)
        {
            return board.get_entity(new Vector2Int(x, y))?.get_component<Piece>();
        }

        public static Vector2Int pos(IEntity entity)
        {
            return entity.transform.pos;
        }
    }

}
