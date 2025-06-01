using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using DG.Tweening;
using UnityEngine;


public class BoardTransformView : MonoBehaviour
{
    private BoardTransform board_transform;

    public void init(BoardTransform board_transform)
    {
        this.board_transform = board_transform;
    }

    public void on_moved(IBoard board, Vector2Int last_pos, Vector2Int dir)
    {
        BoardView board_view = ViewLocator.board_view;

        Func<Task> action;
        if (typeof(PassOverMoveStrategy) == board_transform.move_strategy.GetType()
                && last_pos + dir != board_transform.pos) {
            float dx = Mathf.Abs(dir.x);
            float t = Mathf.Abs((last_pos + dir).x % board.width + 0.5f);
            Vector2 start1 = board_view.get_local_pos(last_pos);
            Vector2 dir_vec = board_view.get_local_pos(last_pos + dir) - start1;
            Vector2 target1 = start1 + (dx - t) * dir_vec;

            Vector2 target2 = board_view.get_local_pos(board_transform.pos);
            Vector2 start2 = target2 - t * dir_vec;

            action = async () =>
            {
                await transform.DOLocalMove(target1, 0.3f * (1.0f - t / dx)).SetEase(Ease.InCubic).AsyncWaitForCompletion();
                transform.localPosition = start2;
                await transform.DOLocalMove(target2, 0.3f * t / dx).SetEase(Ease.OutCubic).AsyncWaitForCompletion();
            };
        }
        else {
            Vector3 target = board_view.get_local_pos(board_transform.pos);

            action = async () =>
            {
                await transform.DOLocalMove(target, 0.3f).SetEase(Ease.InOutCubic).AsyncWaitForCompletion();
            };
        }
        StageLocator.action_manager.enqueue(action);
    }

    public void on_failed_move(IBoard board, Vector2Int target_pos, Vector2Int dir)
    {
        BoardView board_view = ViewLocator.board_view;
        
        Func<Task> action;
        if (typeof(PassOverMoveStrategy) == board_transform.move_strategy.GetType()
                && board_transform.pos + dir != target_pos) {
            float dx = Mathf.Abs(dir.x);
            float t = Mathf.Abs((board_transform.pos + dir).x % board.width + 0.5f);
        
            Vector2 pos = board_view.get_local_pos(board_transform.pos);
            Vector2 dir_vec = board_view.get_local_pos(board_transform.pos + dir) - pos;
            Vector2 target = pos + (dx - t) * dir_vec; 

            action = async () => {
                await transform.DOLocalMove(target, 0.24f).SetEase(Ease.InCubic).AsyncWaitForCompletion();
                await transform.DOLocalMove(pos, 0.2f).SetEase(Ease.OutCirc).AsyncWaitForCompletion();
            };
        }
        else {
            Vector3 target = board_view.get_local_pos(target_pos);
            Vector3 pos = board_view.get_local_pos(board_transform.pos);
            target = pos + (target - pos) * 0.8f;
            action = async () => {
                await transform.DOLocalMove(target, 0.24f).SetEase(Ease.InCubic).AsyncWaitForCompletion();
                await transform.DOLocalMove(pos, 0.2f).SetEase(Ease.OutCirc).AsyncWaitForCompletion();
            };
        }
        StageLocator.action_manager.enqueue(action);
    }
}
