using UnityEngine;


namespace Board.PieceEffect
{
    public class ShieldEffect : PieceEffect, IPreDamageHandler
    {
        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            if (damage)
                system_manager.get_system<PieceEffectSystem>().remove_effect(context, this);
            damage = false;
        }
    }
}