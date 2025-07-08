using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board
{
    public class PieceHandlerSystem : ISystem
    {   
        public IEnumerable<T> get_handlers<T>(Piece piece) where T : IPieceHandler
        {
            if (piece is null || piece.effects is null)
                return new List<T>();
            return new List<T>(piece.effects.OfType<T>());
        }

        public void on_pre_move(PieceContext context, ref bool will_move)
        {
            foreach (var handler in get_handlers<IPreMoveHandler>(context.piece))
                handler?.on_pre_move(context, ref will_move);
        } 

        public void on_pre_attack(PieceContext context, IEntity target)
        {   
            foreach (var handler in get_handlers<IPreAttackHandler>(context.piece))
                handler?.on_pre_attack(context, target);
        }

        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage)
        {
            foreach (var handler in get_handlers<IPreDamageHandler>(context.piece))
                handler?.on_pre_damage(context, attacker, ref damage);
        }

        public void on_post_attack(PieceContext context, IEntity target)
        {
            foreach (var handler in get_handlers<IPostAttackHandler>(context.piece))
                handler?.on_post_attack(context, target);
        }
    
        public void on_reached(PieceContext context)
        {
            foreach (var handler in get_handlers<IReachedHandler>(context.piece))
                handler?.on_reached(context);
        }

        public void on_destroyed(PieceContext context, PieceDestructionType type)
        {
            foreach (var handler in get_handlers<IDestroyedHandler>(context.piece))
                handler?.on_destroyed(context, type);
            
            if (context.piece is not null)
                StageLocator.event_manager.notify(new PieceDestroyedEvent(context.piece, type));
        }
 
        public void on_effect_updated(PieceContext context)
        {
            foreach (var handler in get_handlers<IEffectUpdatedHandler>(context.piece))
                handler?.on_effect_updated(context);
        }
    }
}