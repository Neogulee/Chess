using System.Collections.Generic;
using UnityEngine;


public class BerserkEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.target_team |= piece.team;
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.target_team &= ~piece.team;
    }
}
