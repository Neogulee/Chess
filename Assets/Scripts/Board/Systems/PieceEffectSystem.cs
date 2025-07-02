using System;
using System.Collections.Generic;
using System.Linq;
using Board.PieceEffect;
using UnityEngine;


namespace Board
{
    public class PieceEffectSystem : ISystem
    {
        public event Action<Piece> on_effect_updated;
        private PieceEffectFactory piece_effect_factory;

        public PieceEffectSystem(PieceEffectFactory piece_effect_factory)
        {
            this.piece_effect_factory = piece_effect_factory;
        }

        public void apply_effect(PieceContext context, PieceEffectInfo effect_info)
        {
            Piece piece = context.piece;

            IPieceEffect piece_effect = piece_effect_factory.create(effect_info);
            if (piece.effects.Find(x => x.GetType() == piece_effect.GetType()) is not null)
                return;

            context.piece.effects.Add(piece_effect);
            if (piece_effect is IAppliedHandler handler)
                handler.on_applied(context);

            on_effect_updated?.Invoke(context.piece);
        }   
        
        public void apply_effect(PieceContext context, IEnumerable<PieceEffectInfo> effect_infos)
        {
            foreach (PieceEffectInfo effect in effect_infos)
                apply_effect(context, effect);
        }   
        
        public void remove_effect(PieceContext context, IPieceEffect piece_effect)
        {
            context.piece.effects.Remove(piece_effect);
            if (piece_effect is IRemovedHandler handler)
                handler.on_removed(context);

            on_effect_updated?.Invoke(context.piece);
        }
    }
    
}