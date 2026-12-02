using System.Linq;
using Board;
using UnityEngine;


public class HumanPlayer : PlayerController
{
    private Card picked_card;

    public HumanPlayer(
        IPlayer player,
        ICardManager card_manager,
        ISystemManager system_manager,
        SpellFactory spell_factory,
        IEventManager events)
            : base(player, card_manager, system_manager, spell_factory, events)
    {
        events.register<CardPickedEvent>(on_card_picked);
        events.register<SquareClickedEvent>(on_square_clicked);
    }

    public override void update(IStageState stage_state, ITurnState turn_state)
    {
        base.update(stage_state, turn_state);
        card_manager.draw();
    }

    private void on_square_clicked(SquareClickedEvent param)
    {
        if (turn_state is null || !turn_state.can_act(player.team)
                || picked_card is null || !card_manager.hand.Contains(picked_card))
            return;

        IBoard board = stage_state.board;
        Vector2Int pos = param.pos;
        if (picked_card is PieceCard piece_card) {
            if (!get_placable_pos(board, piece_card).Contains(pos))
                return;

            turn_state.remain_placements--;
            place_piece(board, pos, piece_card);
        }
        else if (picked_card is SpellCard spell_card) {
            if (!use_spell(board, pos, spell_card))
                return;

            turn_state.remain_placements--;
        }
    }

    private void on_card_picked(CardPickedEvent param)
    {
        picked_card = param.card;
    }
}
