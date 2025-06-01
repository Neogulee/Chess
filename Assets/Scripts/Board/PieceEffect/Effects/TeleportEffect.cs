using UnityEngine;


namespace Board.PieceEffect
{
    public class TeleportEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.entity.transform.move_strategy = new PassOverMoveStrategy();
        }
    }
}