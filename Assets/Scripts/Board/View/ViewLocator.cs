using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public static class ViewLocator
{
    public static ObjectManager object_manager = null;
    public static ObjectFactory object_factory = null;
    public static UIManager ui_manager = null;
    public static BoardView board_view = null;

    public static void init()
    {
        object_manager = new();
        object_factory = new();
        ui_manager = null;
        board_view = null;
    }
}