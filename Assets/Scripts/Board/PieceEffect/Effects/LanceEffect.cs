namespace Board.PieceEffect
{
    // Moves once more after destroying an enemy.
    public class LanceEffect : PieceEffect, IPostAttackHandler
    {
        public void on_post_attack(PieceContext context, IEntity target, AttackResult result, MoveRequest request)
        {
            if (result == AttackResult.KILLED)
                request.remaining++;
        }
    }
}
