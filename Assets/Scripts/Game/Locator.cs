using System;


public static class Locator
{
    public static Deck deck = new Deck();
    public static IPlayer player = null;
    public static IInventory inventory = new Inventory();
    public static ILevelManager level_manager;
    public static IFadeManager fade_manager;
    public static ArrowDrawer arrow_drawer;
    // Settable so simulations can be seeded.
    public static Random random = new();
}
