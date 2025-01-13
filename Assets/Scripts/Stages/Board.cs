using System.Collections.Generic;
using UnityEngine;


public interface IBoard
{
    public bool is_out_of_range(Vector2Int pos);
    public BoardTransform get_transform();
}

public class Board : MonoBehaviour, IBoard
{
    [SerializeField] public int width { get; private set; }
    [SerializeField] public int height { get; private set; }
    private List<BoardTransform> transforms;

    public bool is_out_of_range(Vector2Int pos)
    {
        throw new System.NotImplementedException();
    }

    public BoardTransform get_transform()
    {
        throw new System.NotImplementedException();
    }
}
