using UnityEngine;


public interface IPiece
{
    public PieceInfo info { get; }
    public bool is_flipped { get; }
    public void init(PieceInfo info);
    public bool take_damage();
    public void move();
    public void apply_effect(PieceEffect effect);
}

public class Piece : MonoBehaviour, IPiece
{
    public PieceInfo info { get; private set; }
    public bool is_flipped { get; private set; } = false;
    private BoardTransform board_transform;
    public void init(PieceInfo info)
    {
        this.info = info;
        board_transform = GetComponent<BoardTransform>();
    }

    public bool take_damage()
    {
        board_transform.destroy();
        return true;
    }

    public void move()
    {
        foreach (Vector2Int dir in info.moves)
        {
            BoardTransform target = board_transform.check_dir(dir);
            if (target != null) {
                if (target.GetComponent<Piece>().take_damage())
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
