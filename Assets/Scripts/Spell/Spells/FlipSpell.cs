using Board;
using UnityEngine;


public class FlipSpell : Spell
{
    public override bool check_available(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos)
    {
        IEntity entity = stage_state?.board?.get_entity(pos);
        if (entity is null)
            return false;

        Piece piece = entity.get_component<Piece>();
        if (piece is null)
            return false;

        foreach (var move in piece.info.moves)
            if (move.x != 0)
                return true;

        return false;
    }

    public override void use(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos)
    {
        if (!check_available(stage_state, turn_state, player, pos))
            return;

        Piece piece = stage_state.board.get_entity(pos).get_component<Piece>();
        piece.is_flipped = !piece.is_flipped;
        stage_state.get_card_manager(player.team).draw();
    }
}