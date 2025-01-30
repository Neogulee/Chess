using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;


public class BoardTransformView : MonoBehaviour
{
    public BoardTransform board_transform;
    private BoardView board_view;
    public void init(BoardTransform board_transform, BoardView board_view)
    {
        this.board_transform = board_transform;
        this.board_view = board_view;
        board_transform.moved += on_moved;
        board_transform.jumped += on_moved;
        board_transform.destroyed += on_destroyed;
    }

    public void on_moved(Vector2Int last_pos)
    {
        Vector3 target = board_view.get_local_pos(board_transform.pos);
        transform.DOLocalMove(target, 0.3f).SetEase(Ease.OutCubic);
    }

    public void on_destroyed()
    {
        Invoke("destroy", 0.01f);
    }

    public void destroy()
    {
        Destroy(gameObject);
    }
}
