using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;


public interface IPiece
{
    public bool is_destroyed { get; }
    public PieceInfo info { get; }
    public bool is_flipped { get; }
    public bool take_damage(IPiece attacker);
    public void move();
    public void apply_effect(IPieceEffect effect);
    public event Action on_destroyed;
    public List<Func<(IPiece attacker, bool damage), bool>> on_before_damage { get; }
}


public enum Team
{
    WHITE = 0,
    BLACK = 1
}

public class Piece : IBoardComponent, IPiece
{
    public bool is_destroyed { get; private set; } = false;
    public List<Func<(IPiece attacker, bool damage), bool>> on_before_damage { get; } = new();
    public event Action on_destroyed;

    public PieceInfo info { get; private set; }
    public bool is_flipped { get; private set; } = false;
    public BoardTransform board_transform { get; set; }
    public Team team { get; private set; }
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
        foreach (var callback in on_before_damage)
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
        if (Locator.stage_manager.turn_on_team != team)
            return;

        foreach (Vector2Int d in info.moves)
        {
            Vector2Int dir = d;
            dir.y = team == Team.WHITE ? dir.y : -dir.y;
            
            if (is_flipped)
                dir.x *= -1;

            if (board_transform.board.is_out_of_range(board_transform.pos + dir)) {
                is_flipped ^= true;
                dir.x *= -1;
            }
                
            BoardTransform target = board_transform.check_dir(dir);
            if (target != null) {
                if (target.get_component<Piece>().take_damage(this))
                    board_transform.move(dir);
                break;
            }

            board_transform.move(dir);
            if (check_goal_reached())
                break;
        }        
    }
    
    public bool check_goal_reached()
    {
        Team opponent = 1 - team;
        if (Locator.board.is_back_rank(opponent, board_transform.pos.y)) {
            board_transform.destroy();
            Locator.players[opponent].take_damage(1);
            return true;
        }
        return false;
    }

    public void apply_effect(IPieceEffect effect)
    {
        
    }
}
