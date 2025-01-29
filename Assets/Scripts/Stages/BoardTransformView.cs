using System.Collections.Generic;
using UnityEngine;


public class BoardTransformView : MonoBehaviour
{
    public BoardTransform board_transform;
    public void init(BoardTransform board_transform)
    {
        this.board_transform = board_transform;
    }
}
