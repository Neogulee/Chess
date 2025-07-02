using UnityEngine;


namespace Board.PieceEffect
{
    public class BombEffect : PieceEffect, IPreDamageHandler, IDestroyedHandler
    {
        private IEntity attacker = null;

        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            this.attacker = attacker;
        }

        public void on_destroyed(PieceContext context, PieceDestructionType destruction_type)
        {
            if (destruction_type == PieceDestructionType.DEFAULT && attacker is not null)
                system_manager.get_system<PieceSystem>().attack(context, attacker);
        }
    }
}