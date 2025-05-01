using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;


public interface IPiece : IBoardComponent
{
    public PieceInfo info { get; }
    public Team team { get; }
    public List<IPieceEffect> effects { get; }
    
    public bool is_destroyed { get; }
    public bool is_flipped { get; set; }

    public bool take_damage(IPiece attacker);
    public void move();
    public void move(List<Vector2Int> moves);
    public void add_effect(IPieceEffect effect);

    public event Action on_destroyed, on_reached, on_effect_updated, on_post_attack;
    public event Action<IPiece> on_pre_attack;
    public List<Func<(IPiece attacker, bool damage), bool>> pre_damage_handlers { get; }
    public List<Func<bool, bool>> pre_move_handlers { get; }
}


public enum Team
{
    WHITE = 0,
    BLACK = 1
}


public class Piece : IPiece
{
    public PieceInfo info { get; private set; }
    public BoardTransform board_transform { get; set; }
    public Team team { get; private set; }
    public List<IPieceEffect> effects { get; private set; } = new();

    public bool is_destroyed { get; private set; } = false;
    public bool is_flipped { get; set; } = false;

    public event Action on_destroyed, on_reached, on_effect_updated, on_post_attack;
    public event Action<IPiece> on_pre_attack;
    public List<Func<(IPiece attacker, bool damage), bool>> pre_damage_handlers { get; } = new();
    public List<Func<bool, bool>> pre_move_handlers { get; } = new();

    public Piece(PieceInfo info, Team team)
    {
        this.info = info;
        this.team = team;
    }

    public void update()
    {
        move();
    }

    public bool take_damage(IPiece attacker)
    {
        if (is_destroyed)
            return false;

        bool damage = true;
        foreach (var callback in pre_damage_handlers)
            damage = callback((attacker, damage));
        
        if (damage) {
            is_destroyed = true;
            on_destroyed?.Invoke();
            board_transform.destroy();
        }
        return damage;
    }

    public void move()
    {
        move(info.moves);
    }

    public void move(List<Vector2Int> moves)
    {
        if (Locator.stage_manager.turn_on_team != team || is_destroyed)
            return;

        bool will_move = true;
        foreach (var callback in pre_move_handlers)
            will_move = callback(will_move);

        if (!will_move)
            return;

        foreach (Vector2Int d in moves)
        {
            Vector2Int dir = d;
            dir.y = team == Team.WHITE ? dir.y : -dir.y;
            
            if (is_flipped)
                dir.x *= -1;

            IBoard board = board_transform.board;
            Vector2Int next_pos = board_transform.pos + dir;
            
            dir.y = Mathf.Clamp(next_pos.y, 0, board.height - 1) - board_transform.pos.y;
            if (board_transform.is_out_of_range(dir, Axis.X)) {
                is_flipped ^= true;
                dir.x *= -1;
            }
                
            BoardTransform target = board_transform.check_dir(dir);
            if (target != null) {
                IPiece target_piece = target.get_component<Piece>();
                on_pre_attack?.Invoke(target_piece);
                if (target_piece.team != team)
                    target_piece.take_damage(this);
                    
                if (!is_destroyed) {
                    board_transform.move(dir);
                    check_goal_reached();
                }
                on_post_attack?.Invoke();
                break;
            }
            else
                board_transform.move(dir);

            if (is_destroyed || check_goal_reached())
                break;
        }        
    }

    public bool check_goal_reached()
    {
        Team opponent = 1 - team;
        if (Locator.board.is_back_rank(opponent, board_transform.pos.y)) {
            is_destroyed = true;
            Locator.players[opponent].take_damage(1);
            on_reached?.Invoke();
            board_transform.destroy();
            return true;
        }
        return false;
    }

    public void add_effect(IPieceEffect effect)
    {
        effects.Add(effect);
        on_effect_updated?.Invoke();
    }
}
