namespace Board.PieceEffect
{
    // Skips every other move.
    public class SlowEffect : PieceEffect, IPreMoveHandler
    {
        public int priority => PieceHandlerPriority.RESTRICT_MOVE;
        private bool is_moved_last = false;

        public void on_pre_move(PieceContext context, MoveRequest request)
        {
            if (request.remaining <= 0)
                return;

            if (is_moved_last)
                request.remaining = 0;
            if (!request.is_simulation)
                is_moved_last = !is_moved_last;
        }
    }
}
