using System.Collections.Generic;
using Board;


public interface IStageState
{
    public IBoard board { get; }
    // Events of this stage (rules subscribe here).
    public IEventManager events { get; }
    public IPlayer get_player(Team team);
    public ICardManager get_card_manager(Team team);
}


public class StageState : IStageState
{
    private readonly Dictionary<Team, IPlayer> players;
    private readonly Dictionary<Team, ICardManager> card_managers;
    public IBoard board { get; }
    public IEventManager events { get; }

    public StageState(
            IBoard board,
            Dictionary<Team, IPlayer> players,
            Dictionary<Team, ICardManager> card_managers,
            IEventManager events)
    {
        this.board = board;
        this.players = players;
        this.card_managers = card_managers;
        this.events = events;
    }

    public IPlayer get_player(Team team)
    {
        return players.TryGetValue(team, out IPlayer player) ? player : null;
    }

    public ICardManager get_card_manager(Team team)
    {
        return card_managers.TryGetValue(team, out ICardManager card_manager) ? card_manager : null;
    }
}


public static class StageEventBridge
{
    // Forwards board events to the stage's event manager so that stage rules can react to them.
    public static void connect(ISystemManager system_manager, IStageState stage_state)
    {
        system_manager.get_system<PieceSystem>().on_piece_destroyed += (piece, type) =>
            stage_state.events.notify(new PieceDestroyedEvent(piece, type));
    }
}
