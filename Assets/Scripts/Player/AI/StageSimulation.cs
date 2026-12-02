using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


// An isolated, view-less copy of a stage. It runs the real game rules (pieces, effects and
// stage rules), so predictions never drift away from how the game actually plays.
public class StageSimulation
{
    private static readonly Team[] TEAMS = { Team.WHITE, Team.BLACK };

    public IStageState stage_state { get; }
    public ISystemManager system_manager { get; }
    public bool is_over => TEAMS.Any(team => stage_state.get_player(team).is_depleted);

    private readonly Dictionary<IEntity, IEntity> copies = new();
    private readonly Dictionary<Team, int> destroyed_pieces = new() { { Team.WHITE, 0 }, { Team.BLACK, 0 } };

    public StageSimulation(IStageState source, IEnumerable<IStageRule> rules)
    {
        IBoard board = new Board.Board(source.board.width, source.board.height, source.board.rules.clone());
        system_manager = new SystemManager(board);

        Dictionary<Team, IPlayer> players = new();
        Dictionary<Team, ICardManager> card_managers = new();
        foreach (Team team in TEAMS)
        {
            IPlayer player = source.get_player(team);
            players[team] = new Player(team, player.max_hp, player.hp);
            card_managers[team] = NullCardManager.instance;
        }

        stage_state = new StageState(board, players, card_managers, new EventManager());
        StageEventBridge.connect(system_manager, stage_state);
        system_manager.get_system<PieceSystem>().on_piece_destroyed += on_piece_destroyed;

        foreach (IStageRule rule in rules)
            rule.rebind(stage_state);

        EntitySystem entity_system = system_manager.get_system<EntitySystem>();
        foreach (IEntity entity in source.board.get_entities<Piece>())
        {
            Piece piece = entity.get_component<Piece>();
            if (piece.is_destroyed)
                continue;

            IEntity copy = entity_system.create(piece.clone(system_manager));
            copy.transform.pos = entity.transform.pos;
            copy.transform.move_strategy = entity.transform.move_strategy;
            copies[entity] = copy;
        }
    }

    public IEntity place(PieceCard card, Vector2Int pos, Team team)
    {
        ITurnState turn_state = new TurnState(team, 0);
        system_manager.start_turn(stage_state, turn_state);
        return system_manager.piece_factory.create(card.piece_info, pos, team, card.piece_effects);
    }

    // Moves the pieces of the team, as at the end of its turn.
    public void resolve_turn(Team team)
    {
        if (is_over)
            return;

        ITurnState turn_state = new TurnState(team, 0) { phase = TurnPhase.RESOLVING };
        system_manager.start_turn(stage_state, turn_state);
        system_manager.end_turn(stage_state, turn_state);
    }

    // The simulated copy of a piece entity of the source stage, or null.
    public IEntity copy_of(IEntity source)
    {
        return copies.TryGetValue(source, out IEntity copy) ? copy : null;
    }

    public int get_destroyed_pieces(Team team)
    {
        return destroyed_pieces[team];
    }

    private void on_piece_destroyed(Piece piece, PieceDestructionType type)
    {
        if (type == PieceDestructionType.DEFAULT && destroyed_pieces.ContainsKey(piece.team))
            destroyed_pieces[piece.team]++;
    }
}
