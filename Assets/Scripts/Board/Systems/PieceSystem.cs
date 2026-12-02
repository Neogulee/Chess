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
        public event Action<Piece, PieceDestructionType> on_piece_destroyed;

        private readonly EntitySystem entity_system;
        private readonly TransformSystem transform_system;
        private readonly PieceHandlerSystem piece_handler_system;

        public PieceSystem(
                EntitySystem entity_system,
                TransformSystem transform_system,
                PieceHandlerSystem piece_handler_system)
        {
            this.entity_system = entity_system;
            this.transform_system = transform_system;
            this.piece_handler_system = piece_handler_system;
        }

        // Moves every piece of the team whose turn ends, front pieces first.
        public void update(IStageState stage_state, ITurnState turn_state)
        {
            Team team = turn_state.turn_on_team;
            IBoard board = stage_state.board;
            int dir = board.get_dir(team);

            var entities = board.get_entities<Piece>()
                    .Where(entity => entity.get_component<Piece>().team == team)
                    .OrderByDescending(entity => entity.transform.pos.y * dir)
                    .ThenBy(entity => entity.transform.pos.x)
                    .ToList();

            foreach (var entity in entities)
            {
                Piece piece = entity.get_component<Piece>();
                if (board.rules.fresh_pieces_wait && piece.is_fresh)
                    continue;
                move(new PieceContext(entity, stage_state, turn_state));
            }

            foreach (var entity in entities)
                entity.get_component<Piece>().is_fresh = false;
        }

        // Returns false if the piece was already destroyed.
        public bool destroy(
                PieceContext context,
                PieceDestructionType destruction_type = PieceDestructionType.DEFAULT,
                IEntity source = null)
        {
            Piece piece = context.piece;
            if (piece is null || piece.is_destroyed)
                return false;

            // Mark first: destruction handlers can trigger further attacks (e.g. bombs),
            // which must not destroy this piece again.
            piece.is_destroyed = true;
            piece_handler_system.on_destroyed(context, destruction_type, source);
            on_piece_destroyed?.Invoke(piece, destruction_type);
            entity_system.destroy(context.entity);
            return true;
        }

        // An attack performed by a living piece.
        public AttackResult attack(PieceContext attacker, IEntity target)
        {
            if (attacker.piece is null || attacker.piece.is_destroyed)
                return AttackResult.NONE;

            return damage(attacker, target);
        }

        // Deals one hit to the target. The source may be null (spells) or already destroyed (bombs).
        public AttackResult damage(PieceContext source, IEntity target)
        {
            PieceContext target_context = new(target, source.stage_state, source.turn_state);
            if (target_context.piece is null || target_context.piece.is_destroyed)
                return AttackResult.NONE;

            bool damaged = true;
            piece_handler_system.on_pre_damage(target_context, source.entity, ref damaged);
            if (!damaged)
                return AttackResult.BLOCKED;

            destroy(target_context, PieceDestructionType.DEFAULT, source.entity);
            return AttackResult.KILLED;
        }

        public void move(PieceContext context)
        {
            move(context, context.piece.info.moves);
        }

        // A voluntary move following the given pattern. Move effects (sleep, charge, ...) apply.
        public void move(PieceContext context, IReadOnlyList<Vector2Int> pattern)
        {
            Piece piece = context.piece;
            if (piece is null || piece.is_destroyed)
                return;

            MoveRequest request = new(1);
            piece_handler_system.on_pre_move(context, request);

            bool lane = context.stage_state.board.rules.movement == MovementMode.LANE;
            while (request.remaining > 0 && !piece.is_destroyed)
            {
                request.remaining--;
                if (lane)
                    execute_lane(context, request);
                else
                    execute_pattern(context, pattern, request);
            }
        }

        // LANE mode: the piece advances straight. Before each step it captures an enemy standing
        // on one of its capture squares (diagonals for pawns and bishops, L-squares for knights).
        private void execute_lane(PieceContext context, MoveRequest request)
        {
            IBoard board = context.stage_state.board;
            IEntity entity = context.entity;
            Piece piece = context.piece;
            int speed = BoardRules.get_lane_speed(piece.info);

            for (int i = 0; i < speed; i++)
            {
                if (find_lane_capture(board, entity, piece) is Vector2Int capture)
                {
                    IEntity target = board.get_entity(entity.transform.pos + capture);
                    resolve_collision(context, target, capture, request);
                    return;
                }

                Vector2Int dir = new(0, board.get_dir(piece.team));
                IEntity blocker = transform_system.check_dir(board, entity.transform, dir);
                if (blocker is not null && blocker != entity)
                {
                    resolve_collision(context, blocker, dir, request);
                    return;
                }

                if (!transform_system.move(board, entity, dir))
                    return;
                if (check_goal_reached(context))
                    return;
            }
        }

        // The capture offset (in board coordinates) of the first hostile piece on a capture square.
        // Squares are checked in a fixed order: nearer ranks first, then left before right.
        private static Vector2Int? find_lane_capture(IBoard board, IEntity entity, Piece piece)
        {
            int dir = board.get_dir(piece.team);
            Vector2Int pos = entity.transform.pos;
            foreach (Vector2Int capture in BoardRules.get_lane_captures(piece.info)
                    .OrderBy(c => Mathf.Abs(c.y)).ThenBy(c => c.x))
            {
                Vector2Int offset = new(capture.x, capture.y * dir);
                Vector2Int target = pos + offset;
                if (board.is_out_of_range(target))
                    continue;
                IEntity occupant = board.get_entity(target);
                if (occupant is not null && is_hostile(piece, occupant.get_component<Piece>()))
                    return offset;
            }
            return null;
        }

        // A forced move by an offset (e.g. knocked back by a spell). Move effects do not apply.
        public bool displace(PieceContext context, Vector2Int offset)
        {
            Piece piece = context.piece;
            if (piece is null || piece.is_destroyed)
                return false;

            if (!transform_system.move(context.stage_state.board, context.entity, offset))
                return false;

            check_goal_reached(context);
            return true;
        }

        private void execute_pattern(PieceContext context, IReadOnlyList<Vector2Int> pattern, MoveRequest request)
        {
            IBoard board = context.stage_state.board;
            IEntity entity = context.entity;
            Piece piece = context.piece;

            foreach (Vector2Int step in pattern)
            {
                var (dir, bounced) = resolve_step(board, entity.transform, piece.team, piece.is_flipped, entity.transform.pos, step);
                if (bounced)
                    piece.is_flipped = !piece.is_flipped;
                if (dir == Vector2Int.zero)
                    continue;

                IEntity target = transform_system.check_dir(board, entity.transform, dir);
                if (target is not null && target != entity)
                {
                    resolve_collision(context, target, dir, request);
                    return;
                }

                transform_system.move(board, entity, dir);
                if (check_goal_reached(context))
                    return;
            }
        }

        private void resolve_collision(PieceContext context, IEntity target, Vector2Int dir, MoveRequest request)
        {
            IBoard board = context.stage_state.board;
            Piece piece = context.piece;
            Piece target_piece = target.get_component<Piece>();

            piece_handler_system.on_pre_attack(context, target);

            AttackResult result = AttackResult.NONE;
            if (is_hostile(piece, target_piece))
                result = attack(context, target);

            // A trade: the attacker falls together with the piece it destroyed.
            if (result == AttackResult.KILLED && board.rules.collision == CollisionMode.TRADE)
                damage(context, context.entity);

            if (piece.is_destroyed)
                return;

            // Moves into the square if the target is gone, otherwise bumps against it.
            if (transform_system.move(board, context.entity, dir) && check_goal_reached(context))
                return;

            piece_handler_system.on_post_attack(context, target, result, request);
        }

        public static bool is_hostile(Piece attacker, Piece target)
        {
            return attacker is not null && target is not null
                    && target.team != Team.NONE
                    && attacker.target_team.HasFlag(target.team);
        }

        // Converts one step of a movement pattern into a board offset for the given position.
        // Pieces bounce off the left/right edges, which flips their direction.
        private (Vector2Int dir, bool bounced) resolve_step(
                IBoard board,
                BoardTransform transform,
                Team team,
                bool is_flipped,
                Vector2Int start,
                Vector2Int step)
        {
            Vector2Int dir = step;
            dir.y *= board.get_dir(team);
            if (is_flipped)
                dir.x = -dir.x;

            // Never step beyond the last rank (e.g. a knight one rank away from the goal).
            dir.y = Mathf.Clamp(start.y + dir.y, 0, board.height - 1) - start.y;

            bool bounced = false;
            if (dir.x != 0) {
                Vector2Int target = transform.move_strategy.calculate_pos(board, start, dir);
                if (board.is_out_of_range(target, Axis.X)) {
                    if (board.rules.wall == WallMode.STRAIGHT) {
                        dir.x = 0;
                    }
                    else {
                        dir.x = -dir.x;
                        bounced = true;
                    }
                }
            }
            return (dir, bounced);
        }

        // Predicts where the piece ends its next move if the board stays as it is.
        // Uses the same step rules and move effects as move(), without changing any state.
        // Attacks are assumed to succeed.
        public Vector2Int predict_destination(IBoard board, IEntity entity)
        {
            Piece piece = entity.get_component<Piece>();
            Vector2Int pos = entity.transform.pos;
            if (piece is null || piece.is_destroyed)
                return pos;

            if (board.rules.fresh_pieces_wait && piece.is_fresh)
                return pos;

            MoveRequest request = new(1, is_simulation: true);
            piece_handler_system.on_pre_move(new PieceContext(piece, entity, null, null), request);

            if (board.rules.movement == MovementMode.LANE)
                return predict_lane_destination(board, entity, piece, request.remaining);

            bool is_flipped = piece.is_flipped;
            Team opponent = piece.team.get_opponent();
            for (int i = 0; i < request.remaining; i++)
            {
                foreach (Vector2Int step in piece.info.moves)
                {
                    var (dir, bounced) = resolve_step(board, entity.transform, piece.team, is_flipped, pos, step);
                    if (bounced)
                        is_flipped = !is_flipped;
                    if (dir == Vector2Int.zero)
                        continue;

                    Vector2Int next = entity.transform.move_strategy.calculate_pos(board, pos, dir);
                    IEntity occupant = board.get_entity(next);
                    if (occupant is not null && occupant != entity) {
                        if (is_hostile(piece, occupant.get_component<Piece>()))
                            pos = next;
                        break;
                    }

                    pos = next;
                    if (board.is_back_rank(opponent, pos.y))
                        return pos;
                }
            }
            return pos;
        }

        private Vector2Int predict_lane_destination(IBoard board, IEntity entity, Piece piece, int moves)
        {
            Vector2Int pos = entity.transform.pos;
            Team opponent = piece.team.get_opponent();
            int dir = board.get_dir(piece.team);
            int speed = BoardRules.get_lane_speed(piece.info);
            List<Vector2Int> captures = BoardRules.get_lane_captures(piece.info)
                    .OrderBy(c => Mathf.Abs(c.y)).ThenBy(c => c.x).ToList();

            for (int m = 0; m < moves; m++)
            {
                for (int i = 0; i < speed; i++)
                {
                    foreach (Vector2Int capture in captures)
                    {
                        Vector2Int target = pos + new Vector2Int(capture.x, capture.y * dir);
                        if (board.is_out_of_range(target))
                            continue;
                        IEntity occupant = board.get_entity(target);
                        if (occupant is not null && occupant != entity && is_hostile(piece, occupant.get_component<Piece>()))
                            return target;
                    }

                    Vector2Int next = pos + new Vector2Int(0, dir);
                    if (board.is_out_of_range(next))
                        return pos;
                    IEntity blocker = board.get_entity(next);
                    if (blocker is not null && blocker != entity) {
                        if (is_hostile(piece, blocker.get_component<Piece>()))
                            return next;
                        return pos;
                    }

                    pos = next;
                    if (board.is_back_rank(opponent, pos.y))
                        return pos;
                }
            }
            return pos;
        }

        public bool check_goal_reached(PieceContext context)
        {
            Piece piece = context.piece;
            if (piece is null || piece.is_destroyed)
                return false;

            IStageState stage_state = context.stage_state;
            Team opponent = piece.team.get_opponent();
            if (!stage_state.board.is_back_rank(opponent, context.entity.transform.pos.y))
                return false;

            destroy(context, PieceDestructionType.REACHED);
            stage_state.get_player(opponent)?.take_damage(1);
            piece_handler_system.on_reached(context);
            return true;
        }
    }
}
