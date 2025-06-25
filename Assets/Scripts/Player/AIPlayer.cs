using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Board;
using Unity.VisualScripting;
using UnityEngine;


public class AIPlayer : PlayerController
{
    public AIPlayer(
        IPlayer player,
        ICardManager card_manager,
        PlacementSystem placement_system,
        PieceFactory piece_factory,
        SpellFactory spell_factory)
            : base(player, card_manager, placement_system, piece_factory, spell_factory) { }

    public override void update(IStageState stage_state, ITurnState turn_state)
    {
        base.update(stage_state, turn_state);

        while (turn_state.remain_placements-- > 0)
        {
            Card card = card_manager.draw();
            var positions = get_placable_pos(stage_state.board, card as PieceCard);
            if (positions.Count() == 0)
                break;

            Vector2Int pos = positions[Locator.random.Next(positions.Count())];
            place_piece(stage_state.board, pos, card as PieceCard);
        }

        StageLocator.event_manager.notify(new EndTurnEvent());
    }
}
