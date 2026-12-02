namespace Board.PieceEffect
{
    public class AccelerationEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            if (context.turn_state is not null)
                context.turn_state.remain_placements++;
        }
    }
}
