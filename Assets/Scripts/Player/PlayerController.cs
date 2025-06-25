using System;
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
    private ISystemManager system_manager;
    private PieceFactory piece_factory;
    private SpellFactory spell_factory;
    private PlacementSystem placement_system;
    private IStageState stage_state = null;
    private ITurnState turn_state = null;

    public PlayerController(
        IPlayer player,
        ICardManager card_manager,
        ISystemManager system_manager,
        PieceFactory piece_factory,
        SpellFactory spell_factory)
    {
        this.player = player;
        this.card_manager = card_manager;
        this.system_manager = system_manager;
        this.placement_system = system_manager.get_system<PlacementSystem>();
        this.piece_factory = piece_factory;
        this.spell_factory = spell_factory;
    }

    protected PlayerController(IPlayer player, ICardManager card_manager, PlacementSystem placement_system, PieceFactory piece_factory)
    {
        this.player = player;
        this.card_manager = card_manager;
        this.placement_system = placement_system;
        this.piece_factory = piece_factory;
    }

    public virtual void update(IStageState stage_state, ITurnState turn_state)
    {
        this.stage_state = stage_state;
        this.turn_state = turn_state;
    }

    public virtual void place_piece(IBoard board, Vector2Int pos, PieceCard piece_card)
    {
        IEntity entity = piece_factory.create(piece_card.piece_info, pos, player.team, piece_card.piece_effects);
        ViewLocator.piece_object_factory.create(entity);
        card_manager.remove_from_hand(piece_card);
        StageLocator.event_manager.notify(new UseCardEvent(piece_card));
    }

    public virtual bool use_spell(IBoard board, Vector2Int pos, SpellCard spell_card)
    {
        ISpell spell = spell_factory.create(spell_card.spell_info);
        SpellContext spell_state = new(system_manager, stage_state, turn_state, player, pos);
        if (!spell.check_available(spell_state))
            return false;

        spell.use(spell_state);
        card_manager.remove_from_hand(spell_card);
        StageLocator.event_manager.notify(new UseCardEvent(spell_card));
        return true;
    }

    public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card)
    {
        if (board is null || card is null)
            return new List<Vector2Int>();

        return placement_system.get_placable_pos(board, player.team, card.piece_effects);
    }
}