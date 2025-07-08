using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public interface IPieceEffect
    {
        public PieceEffectInfo info { get; }
        public IPieceEffect clone();
        public bool destroyed { get; set; }
    }


    public abstract class PieceEffect : IPieceEffect
    {
        public PieceEffectInfo info { get; private set; }
        public bool destroyed { get; set; } = false;
        protected ISystemManager system_manager = null;

        public void init(PieceEffectInfo info, ISystemManager system_manager)
        {
            this.info = info;
            this.system_manager = system_manager;
        }

        public IPieceEffect clone()
        {
            var new_effect = (PieceEffect)MemberwiseClone();
            return new_effect;
        }
    }
}