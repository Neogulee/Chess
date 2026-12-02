using System.Collections.Generic;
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


    // How many times a piece executes its movement pattern in one move.
    // Pre-move handlers adjust it; post-attack handlers may grant extra executions.
    public class MoveRequest
    {
        public int remaining;
        // True while predicting a move: handlers must not change their own state.
        public readonly bool is_simulation;

        public MoveRequest(int remaining, bool is_simulation = false)
        {
            this.remaining = remaining;
            this.is_simulation = is_simulation;
        }
    }


    public enum AttackResult
    {
        // The piece only bumped into something it does not attack.
        NONE,
        // The attack was absorbed (e.g. by a shield).
        BLOCKED,
        KILLED,
    }


    // Lower values run first (see IHandler).
    public static class PieceHandlerPriority
    {
        public const int SKIP_MOVE = -200;
        public const int RESTRICT_MOVE = -100;
        public const int DEFAULT = 0;
        public const int EXTRA_MOVE = 100;
        public const int FILTER_PLACEMENT = 100;
    }


    public interface IPieceHandler : IHandler { }

    public interface IDestroyedHandler : IPieceHandler
    {
        // source: the entity that destroyed the piece, or null.
        public void on_destroyed(PieceContext context, PieceDestructionType type, IEntity source);
    }

    public interface IReachedHandler : IPieceHandler
    {
        public void on_reached(PieceContext context);
    }

    public interface IPreAttackHandler : IPieceHandler
    {
        public void on_pre_attack(PieceContext context, IEntity target);
    }

    public interface IPostAttackHandler : IPieceHandler
    {
        public void on_post_attack(PieceContext context, IEntity target, AttackResult result, MoveRequest request);
    }

    public interface IPreDamageHandler : IPieceHandler
    {
        public void on_pre_damage(PieceContext context, IEntity attacker, ref bool damage);
    }

    public interface IPreMoveHandler : IPieceHandler
    {
        public void on_pre_move(PieceContext context, MoveRequest request);
    }

    public interface IPrePlacementHandler : IPieceHandler
    {
        public void on_pre_placement(IBoard board, Team team, ref List<Vector2Int> positions);
    }
}
