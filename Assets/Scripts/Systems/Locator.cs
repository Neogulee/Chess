using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[InitializeOnLoad]
public static class Locator
{
    public static IPlayer player;
    public static IBoard board;
    public static ICardManager card_manager;
    public static Deck deck = new Deck();
    public static IEventManager event_manager = new EventManager();
    public static IActionManager action_manager = new ActionManager();
    public static IStageManager stage_manager;
    public static ILevelManager level_manager;
    public static PieceEffectPool piece_effect_pool = new();
    public static PieceEffectFactory piece_effect_factory = new();
    public static CardFactory card_factory = new();
    public static CardObjectFactory card_object_factory;
    public static PieceFactory piece_factory;
    public static VFXFactory vfx_factory;
    public static Enemy enemy;
    public static Dictionary<Team, IPlayer> players = new() {{ Team.WHITE, new Player() }, { Team.BLACK, null }};
    public static IPieceEffectIconManager piece_effect_icon_manager;
}
