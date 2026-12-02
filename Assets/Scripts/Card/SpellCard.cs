using System;
using System.Collections.Generic;
using Board;
using Board.PieceEffect;


public class SpellCard : Card
{
    public SpellInfo spell_info;

    public SpellCard(SpellInfo spell_info)
    {
        this.spell_info = spell_info;
    }

    public override Card clone()
    {
        return new SpellCard(spell_info);
    }
}
