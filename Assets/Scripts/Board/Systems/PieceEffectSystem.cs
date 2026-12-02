using System;
using System.Collections.Generic;
using Board.PieceEffect;


namespace Board
{
    public class PieceEffectSystem : ISystem
    {
        public event Action<Piece> on_effect_updated;
        private readonly PieceEffectFactory piece_effect_factory;

        public PieceEffectSystem(PieceEffectFactory piece_effect_factory)
        {
            this.piece_effect_factory = piece_effect_factory;
        }

        // An effect type can be applied to a piece only once.
        public bool apply_effect(PieceContext context, PieceEffectInfo effect_info)
        {
            Piece piece = context.piece;
            Type effect_type = PieceEffectPool.get_type(effect_info);
            if (piece is null || effect_type is null || piece.effects.Exists(x => x.GetType() == effect_type))
                return false;

            IPieceEffect piece_effect = piece_effect_factory.create(effect_info);
            piece.effects.Add(piece_effect);
            if (piece_effect is IAppliedHandler handler)
                handler.on_applied(context);

            on_effect_updated?.Invoke(piece);
            return true;
        }

        public void apply_effect(PieceContext context, IEnumerable<PieceEffectInfo> effect_infos)
        {
            foreach (PieceEffectInfo effect in effect_infos)
                apply_effect(context, effect);
        }

        public bool remove_effect(PieceContext context, IPieceEffect piece_effect)
        {
            if (!context.piece.effects.Remove(piece_effect))
                return false;

            if (piece_effect is IRemovedHandler handler)
                handler.on_removed(context);

            on_effect_updated?.Invoke(context.piece);
            return true;
        }
    }
}
