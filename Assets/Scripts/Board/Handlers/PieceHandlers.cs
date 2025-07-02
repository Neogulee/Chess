using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board
{
    public class PieceContext
    {
        public Piece piece;
        public IEntity entity;
        public IStageState stage_state;
        public ITurnState turn_state;

        public PieceContext(IEntity entity, IStageState stage_state, ITurnState turn_state)
            : this(entity?.get_component<Piece>(), entity, stage_state, turn_state) { }

        public PieceContext(Piece piece, IEntity entity, IStageState stage_state, ITurnState turn_state)
        {
            this.piece = piece;
            this.entity = entity;
            this.stage_state = stage_state;
            this.turn_state = turn_state;
        }
    }

    public interface IPieceHandler : IHandler{ }

    public interface IDestroyedHandler : IPieceHandler
    { 
        public void on_destroyed(PieceContext context, PieceDestructionType type);
    }

    public interface IReachedHandler : IPieceHandler
    { 
        public void on_reached(PieceContext context);
    }

    public interface IEffectUpdatedHandler : IPieceHandler
    { 
        public void on_effect_updated(PieceContext context);
    }

    public interface IPostAttackHandler : IPieceHandler
    { 
        public void on_post_attack(PieceContext context, IEntity target);
    }

    public interface IPreAttackHandler : IPieceHandler
    {   
        public void on_pre_attack(PieceContext context, IEntity target);
    }

    public interface IPreDamageHandler : IPieceHandler
    {
        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage);
    }

    public interface IPreMoveHandler : IPieceHandler
    {
        public void on_pre_move(PieceContext context, ref bool will_move);
    }

    public interface IPrePlacementHandler : IPieceHandler
    {
        public void on_pre_placement(IBoard board, Team team, ref List<Vector2Int> positions);
    }
}