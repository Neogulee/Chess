using UnityEngine;


namespace Board.PieceEffect
{
    public class ShieldEffect : PieceEffect, IPreDamageHandler
    {
        private bool shield = true;

        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            if (!shield)
                return;

            if (damage)
                shield = false;
            damage = false;
        }
    }
}