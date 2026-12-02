namespace Board.PieceEffect
{
    // Strikes back at whatever destroyed this piece.
    public class BombEffect : PieceEffect, IDestroyedHandler
    {
        public void on_destroyed(PieceContext context, PieceDestructionType destruction_type, IEntity source)
        {
            if (destruction_type == PieceDestructionType.DEFAULT && source is not null)
                system_manager.get_system<PieceSystem>().damage(context, source);
        }
    }
}
