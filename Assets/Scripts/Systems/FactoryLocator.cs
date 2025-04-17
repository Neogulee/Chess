using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[InitializeOnLoad]
public static class FactoryLocator
{
    public static PieceEffectFactory piece_effect_factory = new();
    public static CardFactory card_factory = new();
    public static CardObjectFactory card_object_factory;
    public static PieceFactory piece_factory;
    public static VFXFactory vfx_factory;
}
