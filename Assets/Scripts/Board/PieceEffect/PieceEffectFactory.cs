using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    public class PieceEffectFactory
    {
        private ISystemManager system_manager = null;
        private IPieceEffectPool piece_effect_pool = null;

        public PieceEffectFactory(ISystemManager system_manager, IPieceEffectPool piece_effect_pool)
        {
            this.system_manager = system_manager;
            this.piece_effect_pool = piece_effect_pool;
        }

        public IPieceEffect create(PieceEffectInfo info)
        {
            Type type = piece_effect_pool.get_type(info);
            if (type is null || !typeof(PieceEffect).IsAssignableFrom(type))
                throw new Exception($"Effect '{type}' not found.");

            PieceEffect piece_effect = (PieceEffect)Activator.CreateInstance(type);
            piece_effect.init(info, system_manager);
            return piece_effect;
        }
    }
}
