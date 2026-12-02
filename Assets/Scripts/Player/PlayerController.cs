using System.Collections.Generic;
using Board;
using UnityEngine;


public interface IPlayerController
{
    public IPlayer player { get; }
    public ICardManager card_manager { get; }
    public void update(IStageState stage_state, ITurnState turn_state);
    public void place_piece(IBoard board, Vector2Int pos, PieceCard piece_card);
    public bool use_spell(IBoard board, Vector2Int pos, SpellCard spell_card);
    public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card);
}


public abstract class PlayerController : IPlayerController
{
    public IPlayer player { get; }
    public ICardManager card_manager { get; }
    protected readonly ISystemManager system_manager;
    protected readonly IEventManager events;
    private readonly SpellFactory spell_factory;
    private readonly PlacementSystem placement_system;
    protected IStageState stage_state = null;
    protected ITurnState turn_state = null;

    protected PlayerController(
        IPlayer player,
        ICardManager card_manager,
        ISystemManager system_manager,
        SpellFactory spell_factory,
        IEventManager events)
    {
        this.player = player;
        this.card_manager = card_manager;
        this.system_manager = system_manager;
        this.spell_factory = spell_factory;
        this.events = events;
        placement_system = system_manager.get_system<PlacementSystem>();
    }

    // Called when this player's turn starts.
    public virtual void update(IStageState stage_state, ITurnState turn_state)
    {
        this.stage_state = stage_state;
        this.turn_state = turn_state;
    }

    public virtual void place_piece(IBoard board, Vector2Int pos, PieceCard piece_card)
    {
        card_manager.remove_from_hand(piece_card);
        system_manager.piece_factory.create(piece_card.piece_info, pos, player.team, piece_card.piece_effects);
        events.notify(new UseCardEvent(piece_card));
    }

    // The card is consumed only if the spell can be used at the position.
    public virtual bool use_spell(IBoard board, Vector2Int pos, SpellCard spell_card)
    {
        ISpell spell = spell_factory.create(spell_card.spell_info);
        if (spell is null)
            return false;

        SpellContext context = new(system_manager, stage_state, turn_state, player, pos);
        if (!spell.check_available(context))
            return false;

        card_manager.remove_from_hand(spell_card);
        spell.use(context);
        events.notify(new UseCardEvent(spell_card));
        return true;
    }

    public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card)
    {
        if (board is null || card is null)
            return new List<Vector2Int>();

        return placement_system.get_placable_pos(board, player.team, card.piece_effects);
    }
}
