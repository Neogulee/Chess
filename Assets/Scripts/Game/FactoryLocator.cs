using Board;
using Board.PieceEffect;


public static class FactoryLocator
{
    public static CardFactory card_factory = new();
    public static CardObjectFactory card_object_factory;
    public static VFXFactory vfx_factory;
}
