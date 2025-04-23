using System;
using UnityEngine;


public class AccelerationEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        Locator.stage_manager.remain_placements += 1;
    }
}