namespace Board.PieceEffect
{
    public class TeleportEffect : PieceEffect, IAppliedHandler, IRemovedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.entity.transform.move_strategy = new PassOverMoveStrategy();
        }

        public void on_removed(PieceContext context)
        {
            context.entity.transform.move_strategy = new DefaultMoveStrategy();
        }
    }
}
