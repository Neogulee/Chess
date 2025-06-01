using System.Collections.Generic;
using Board.PieceEffect;
using UnityEditor;
using UnityEngine;


public static class Locator
{
    public static Deck deck = new Deck();
    public static IInventory inventory = new Inventory();
    public static ILevelManager level_manager;
    public static IPieceEffectPool piece_effect_pool = new PieceEffectPool();
    public static IPieceEffectIconManager piece_effect_icon_manager;
    public static IFadeManager fade_manager;
    public static ArrowDrawer arrow_drawer;
}
