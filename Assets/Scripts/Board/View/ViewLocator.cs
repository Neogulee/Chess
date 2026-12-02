using Board;
using Board.PieceEffect;


public static class ViewLocator
{
    public static ObjectManager object_manager = null;
    public static ObjectFactory object_factory = null;
    public static PieceObjectFactory piece_object_factory = null;
    public static ViewManager view_manager = null;
    public static BoardView board_view = null;

    public static void init()
    {
        object_manager = new();
        object_factory = new();
        piece_object_factory = null;
        view_manager = null;
        board_view = null;
    }
}