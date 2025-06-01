using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    public class PieceEffectFactory
    {
        private ISystemManager system_manager = null;

        public PieceEffectFactory(ISystemManager system_manager)
        {
            this.system_manager = system_manager;
        }

        public IPieceEffect create(PieceEffectInfo info)
        {
            Type type = PieceEffectPool.get_type(info);
            if (type is null || !typeof(PieceEffect).IsAssignableFrom(type))
                throw new Exception($"Effect '{type}' not found.");

            PieceEffect piece_effect = (PieceEffect)Activator.CreateInstance(type);
            piece_effect.init(info, system_manager);
            return piece_effect;
        }
    }
}
