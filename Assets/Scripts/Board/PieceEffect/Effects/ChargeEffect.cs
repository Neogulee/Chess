namespace Board.PieceEffect
{
    // The first move is executed twice.
    public class ChargeEffect : PieceEffect, IPreMoveHandler
    {
        public int priority => PieceHandlerPriority.EXTRA_MOVE;
        private bool is_charged = false;

        public void on_pre_move(PieceContext context, MoveRequest request)
        {
            if (request.remaining <= 0 || is_charged)
                return;

            request.remaining++;
            if (!request.is_simulation)
                is_charged = true;
        }
    }
}
