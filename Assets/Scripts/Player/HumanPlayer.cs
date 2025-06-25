using System;
using System.Linq;
using Board;
using UnityEngine;


public class HumanPlayer : PlayerController
{
    private Card selected_card;
    private IStageState stage_state;
    private ITurnState turn_state;

    public HumanPlayer(
        IPlayer player,
        ICardManager card_manager,
        PlacementSystem placement_system,
        PieceFactory piece_factory,
        SpellFactory spell_factory)
            : base(player, card_manager, placement_system, piece_factory, spell_factory)
    { 
        StageLocator.event_manager.register<CardSelectedEvent>(on_card_selected);
        StageLocator.event_manager.register<SquareClickedEvent>(on_square_clicked);
    }

    public override void update(IStageState stage_state, ITurnState turn_state)
    {
        base.update(stage_state, turn_state);
        
        this.stage_state = stage_state;
        this.turn_state = turn_state;
        card_manager.draw(1);
    }

    private void on_square_clicked(SquareClickedEvent param)
    {
        IBoard board = stage_state.board;
        Vector2Int pos = param.pos;
        if (selected_card is PieceCard piece_card) {
            if (board.get_entity(pos) is not null
                    || !get_placable_pos(board, piece_card).Contains(pos)
                    || turn_state.turn_on_team != player.team
                    || turn_state.remain_placements <= 0)
                return;

            turn_state.remain_placements--;
            place_piece(board, pos, piece_card);
        }
        else if (selected_card is SpellCard spell_card) {
            ISpell spell = spell_factory.create(spell_card.spell_info);
            if (!spell.check_available(stage_state, turn_state, player, pos))
                return;

            turn_state.remain_placements--;
            use_spell(board, pos, spell_card);
        }
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        selected_card = param.card;
    }
}