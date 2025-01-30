using UnityEngine;


public interface IPiece
{
    public PieceInfo info { get; }
    public bool is_flipped { get; }
    public bool take_damage();
    public void move();
    public void apply_effect(PieceEffect effect);
}


public class Piece : IBoardComponent, IPiece
{
    public PieceInfo info { get; private set; }
    public bool is_flipped { get; private set; } = false;
    public BoardTransform board_transform { get; set; }
    public Piece(PieceInfo info)
    {
        this.info = info;
    }

    public void update()
    {
        move();
    }

    public bool take_damage()
    {
        board_transform.destroy();
        return true;
    }

    public void move()
    {
        foreach (Vector2Int d in info.moves)
        {
            Vector2Int dir = d;
            if (is_flipped)
                dir.x *= -1;

            if (board_transform.board.is_out_of_range(board_transform.pos + dir)) {
                is_flipped ^= true;
                dir.x *= -1;
            }
                
            BoardTransform target = board_transform.check_dir(dir);
            if (target != null) {
                if (target.get_component<Piece>().take_damage())
                    board_transform.move(dir);
                break;
            }

            board_transform.move(dir);
        }        
    }
    
    public void apply_effect(PieceEffect effect)
    {
        
    }
}
