namespace Board.PieceEffect
{
    // Skips the first move.
    public class SleepEffect : PieceEffect, IPreMoveHandler
    {
        public int priority => PieceHandlerPriority.SKIP_MOVE;
        private bool is_delayed = false;

        public void on_pre_move(PieceContext context, MoveRequest request)
        {
            if (request.remaining <= 0 || is_delayed)
                return;

            request.remaining = 0;
            if (!request.is_simulation)
                is_delayed = true;
        }
    }
}
