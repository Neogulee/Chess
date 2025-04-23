using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;


public class BoardTransformView : MonoBehaviour
{
    public event Action on_object_destroyed;
    public BoardTransform board_transform;
    private BoardView board_view;
    public void init(BoardTransform board_transform, BoardView board_view)
    {
        this.board_transform = board_transform;
        this.board_view = board_view;
        board_transform.moved += on_moved;
        board_transform.jumped += on_moved;
        board_transform.destroyed += on_destroyed;
        board_transform.is_failed_move += is_failed_move;
    }

    void OnDestroy()
    {
        board_transform.moved -= on_moved;
        board_transform.jumped -= on_moved;
        board_transform.destroyed -= on_destroyed;
        board_transform.is_failed_move -= is_failed_move;
    }

    public void destroy()
    {
        on_object_destroyed?.Invoke();
        Destroy(gameObject);
    }

    private void on_moved(Vector2Int last_pos)
    {
        Locator.action_manager.enqueue(async () => {
            Vector3 target = board_view.get_local_pos(board_transform.pos);
            await transform.DOLocalMove(target, 0.3f).SetEase(Ease.InOutCubic).AsyncWaitForCompletion();
        });
    }

    private void is_failed_move(Vector2Int target_pos)
    {
        Locator.action_manager.enqueue(async () => {
            Vector3 target = board_view.get_local_pos(target_pos);
            Vector3 pos = board_view.get_local_pos(board_transform.pos);
            target = pos + (target - pos) * 0.8f;
            await transform.DOLocalMove(target, 0.24f).SetEase(Ease.InCubic).AsyncWaitForCompletion();
            await transform.DOLocalMove(pos, 0.2f).SetEase(Ease.OutCirc).AsyncWaitForCompletion();
        });
    }

    private void on_destroyed()
    {
        Locator.action_manager.enqueue(() => {
            Invoke("destroy", 0.25f);
            return Task.CompletedTask;
        });
    }
}
