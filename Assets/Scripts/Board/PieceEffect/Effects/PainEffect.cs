namespace Board.PieceEffect
{
    public class PainEffect : PieceEffect, IDestroyedHandler
    {
        public void on_destroyed(PieceContext context, PieceDestructionType destruction_type, IEntity source)
        {
            if (destruction_type == PieceDestructionType.DEFAULT)
                context.stage_state?.get_player(context.piece.team)?.take_damage(1);
        }
    }
}
