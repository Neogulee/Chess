using System;
using System.Collections.Generic;
using UnityEngine;


public class SpellFactory
{
    public ISpell create(SpellInfo info)
    {
        return SpellPool.get(info)?.clone();
    }
}
