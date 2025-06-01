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
    public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card);
}


public abstract class PlayerController : IPlayerController
{
    public IPlayer player { get; }
    public ICardManager card_manager { get; }
    private PlacementSystem placement_system;
    private PieceFactory piece_factory;

    public PlayerController(
        IPlayer player,
        ICardManager card_manager,
        PlacementSystem placement_system,
        PieceFactory piece_factory)
    {
        this.player = player;
        this.card_manager = card_manager;
        this.placement_system = placement_system;
        this.piece_factory = piece_factory;
    }

    public abstract void update(IStageState stage_state, ITurnState turn_state);
    
    public virtual void place_piece(IBoard board, Vector2Int pos, PieceCard piece_card)
    {
        IEntity entity = piece_factory.create(piece_card.piece_info, pos, player.team, piece_card.piece_effects);
        ViewLocator.piece_object_factory.create(entity);
        card_manager.remove_from_hand(piece_card);
    }

    public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card)
    {
        if (board is null || card is null)
            return new List<Vector2Int>();

        return placement_system.get_placable_pos(board, player.team, card.piece_effects);
    }
}