using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    public class BerserkEffect : PieceEffect, IAppliedHandler, IRemovedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.piece.target_team |= context.piece.team;
        }
    
        public void on_removed(PieceContext context)
        {
            context.piece.target_team ^= context.piece.team;
        }
    }
}
