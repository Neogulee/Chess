using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board
{
    public enum PieceDestructionType
    {
        DEFAULT,
        REACHED
    };

    public class PieceSystem : ISystem
    {
        private EntitySystem entity_system;
        private TransformSystem transform_system;
        private PieceHandlerSystem piece_handler_system;

        public PieceSystem(
                EntitySystem entity_system,
                TransformSystem transform_system,
                PieceHandlerSystem piece_handler_system)
        {
            this.entity_system = entity_system;
            this.transform_system = transform_system;
            this.piece_handler_system = piece_handler_system;
        }

        public void update(IStageState stage_state, ITurnState turn_state)
        {
            var entities = stage_state.board.get_entities<Piece>().ToList();
            entities.Sort((a, b) =>
            {
                var ta = a.transform;
                var tb = b.transform;
                if (ta.pos.y != tb.pos.y)
                    return (ta.pos.y < tb.pos.y ^ turn_state.turn_on_team == Team.WHITE) ? -1 : 1;
                if (ta.pos.x != tb.pos.x)
                    return ta.pos.x < tb.pos.x ? -1 : 1;
                return 0;
            });

            foreach (var entity in entities)
            {
                Piece piece = entity.get_component<Piece>();
                if (piece.team != turn_state.turn_on_team)
                    continue;

                PieceContext context = new(
                    piece,
                    entity,
                    stage_state,
                    turn_state
                );
                move(context);
            }
        }

        public void destroy(PieceContext context, PieceDestructionType destruction_type=PieceDestructionType.DEFAULT)
        {
            if (context.piece is null)
                return;
                
            piece_handler_system.on_destroyed(context, destruction_type);
            context.piece.is_destroyed = true;
            entity_system.destroy(context.entity);
        }

        public bool attack(PieceContext context, IEntity target)
        {
            if (context.piece?.is_destroyed == true)
                return false;

            IEntity attacker = context.entity;
            PieceContext target_context = new(
                target,
                context.stage_state,
                context.turn_state
            );

            bool damage = true;
            piece_handler_system.on_pre_damage(target_context, attacker, ref damage);

            if (damage)
                destroy(target_context);

            return damage;
        }

        public void move(PieceContext context)
        {
            move(context, context.piece.info.moves);
        }

        public void move(PieceContext context, List<Vector2Int> moves)
        {
            IBoard board = context.stage_state.board;
            IEntity entity = context.entity;
            Piece piece = context.piece;

            if (piece.is_destroyed)
                return;

            bool will_move = true;
            piece_handler_system.on_pre_move(context, ref will_move);

            if (!will_move)
                return;

            foreach (Vector2Int d in moves)
            {
                Vector2Int dir = get_next_move(board, entity, d);
                piece.is_flipped = (dir.x * d.x < 0) ^ piece.is_flipped ? !piece.is_flipped : piece.is_flipped;

                IEntity target = transform_system.check_dir(board, entity.transform, dir);
                if (target != null)
                {
                    Piece target_piece = target.get_component<Piece>();
                    piece_handler_system.on_pre_attack(context, target);
                    if (piece.target_team.HasFlag(target_piece.team))
                        attack(context, target);

                    if (!piece.is_destroyed) {
                        transform_system.move(board, entity, dir);
                        check_goal_reached(context);
                    }
                    piece_handler_system.on_post_attack(context, target);
                    break;
                }
                else
                    transform_system.move(board, entity, dir);

                if (piece.is_destroyed || check_goal_reached(context))
                    break;
            }
        }

        public Vector2Int get_next_move(IBoard board, IEntity entity, Vector2Int dir, Vector2Int start)
        {
            Piece piece = entity.get_component<Piece>();

            dir.y *= board.get_dir(piece.team);

            if (piece.is_flipped)
                dir.x *= -1;

            Vector2Int next_pos = start + dir;
            dir.y = Mathf.Clamp(next_pos.y, 0, board.height - 1) - start.y;
            if (transform_system.is_out_of_range(board, entity.transform, dir, Axis.X))
                dir.x *= -1;

            return dir;
        }

        public Vector2Int get_next_move(IBoard board, IEntity entity, Vector2Int dir)
        {
            return get_next_move(board, entity, dir, entity.transform.pos);
        }

        public Vector2Int get_next_pos(IBoard board, IEntity entity)
        {
            Piece piece = entity.get_component<Piece>();
            bool is_flipped = piece.is_flipped;
            Vector2Int pos = entity.transform.pos;

            foreach (Vector2Int d in piece.info.moves)
            {
                Vector2Int dir = get_next_move(board, entity, d, pos);
                is_flipped = (dir.x * d.x < 0) ^ is_flipped ? !is_flipped : is_flipped;
                pos += dir;
            }

            return pos;
        }

        public bool check_goal_reached(PieceContext context)
        {
            IEntity entity = context.entity;
            Piece piece = context.piece;
            IStageState stage_state = context.stage_state;

            Team opponent = piece.team.get_opponent();
            if (stage_state.board.is_back_rank(opponent, entity.transform.pos.y))
            {
                destroy(context, PieceDestructionType.REACHED);
                stage_state.get_player(piece.team.get_opponent()).take_damage(1);
                piece_handler_system.on_reached(context);
                return true;
            }
            return false;
        }

    }
}