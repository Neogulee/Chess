using UnityEngine;


public class TeleportEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.board_transform.move_strategy = new PassOverMoveStrategy();
    }
}