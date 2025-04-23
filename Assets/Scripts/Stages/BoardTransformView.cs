using System.Collections.Generic;
using System.Threading.Tasks;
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

    void OnDestroy()
    {
        board_transform.moved -= on_moved;
        board_transform.jumped -= on_moved;
        board_transform.destroyed -= on_destroyed;
    }

    public void destroy()
    {
        Destroy(gameObject);
    }

    private void on_moved(Vector2Int last_pos)
    {
        Locator.action_manager.enqueue(async () => {
            Vector3 target = board_view.get_local_pos(board_transform.pos);
            await transform.DOLocalMove(target, 0.3f).SetEase(Ease.OutCubic).AsyncWaitForCompletion();
        });
    }

    private void on_destroyed()
    {
        Locator.action_manager.enqueue(() => {
            Invoke("destroy", 0.15f);
            return Task.CompletedTask;
        });
    }
}
