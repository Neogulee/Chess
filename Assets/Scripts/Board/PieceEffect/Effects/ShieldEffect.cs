namespace Board.PieceEffect
{
    // Blocks the first hit, then disappears.
    public class ShieldEffect : PieceEffect, IPreDamageHandler
    {
        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            if (!damage)
                return;

            damage = false;
            system_manager.get_system<PieceEffectSystem>().remove_effect(context, this);
        }
    }
}
