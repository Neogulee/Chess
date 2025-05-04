using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public static class Locator
{
    public static IPlayer player;
    public static IBoard board;
    public static ICardManager card_manager;
    public static Deck deck = new Deck();
    public static IInventory inventory = new Inventory();
    public static IEventManager event_manager = new EventManager();
    public static IActionManager action_manager = new ActionManager();
    public static IStageManager stage_manager;
    public static ILevelManager level_manager;
    public static Enemy enemy;
    public static Dictionary<Team, IPlayer> players = new() {{ Team.WHITE, new Player() }, { Team.BLACK, null }};
    public static IPieceEffectIconManager piece_effect_icon_manager;
    public static IFadeManager fade_manager;
    public static IPieceEffectPool piece_effect_pool = new PieceEffectPool();
    public static ArrowDrawer arrow_drawer;
}
