using System;
using System.Collections.Generic;
using System.Linq;


namespace Board
{
    // Dispatches piece events to the effects of a piece, ordered by handler priority.
    public class PieceHandlerSystem : ISystem
    {
        public IReadOnlyList<T> get_handlers<T>(Piece piece) where T : IPieceHandler
        {
            if (piece?.effects is null)
                return Array.Empty<T>();

            // A snapshot, so handlers may add or remove effects while being dispatched.
            return new HandlerManager<T>(piece.effects.OfType<T>()).ToList();
        }

        public void on_pre_move(PieceContext context, MoveRequest request)
        {
            foreach (var handler in get_handlers<IPreMoveHandler>(context.piece))
                handler.on_pre_move(context, request);
        }

        public void on_pre_attack(PieceContext context, IEntity target)
        {
            foreach (var handler in get_handlers<IPreAttackHandler>(context.piece))
                handler.on_pre_attack(context, target);
        }

        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            foreach (var handler in get_handlers<IPreDamageHandler>(context.piece))
                handler.on_pre_damage(context, attacker, ref damage);
        }

        public void on_post_attack(PieceContext context, IEntity target, AttackResult result, MoveRequest request)
        {
            foreach (var handler in get_handlers<IPostAttackHandler>(context.piece))
                handler.on_post_attack(context, target, result, request);
        }

        public void on_reached(PieceContext context)
        {
            foreach (var handler in get_handlers<IReachedHandler>(context.piece))
                handler.on_reached(context);
        }

        public void on_destroyed(PieceContext context, PieceDestructionType type, IEntity source)
        {
            foreach (var handler in get_handlers<IDestroyedHandler>(context.piece))
                handler.on_destroyed(context, type, source);
        }
    }
}
