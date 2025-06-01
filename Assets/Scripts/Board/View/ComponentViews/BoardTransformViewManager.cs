using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using DG.Tweening;
using UnityEngine;


public class BoardTransformViewManager : ComponentViewManager<TransformSystem, BoardTransform, BoardTransformView>
{
    public override void bind(TransformSystem system)
    {
        system.on_moved += on_moved;
        system.on_failed_move += on_failed_move;
    }

    public override void unbind(TransformSystem system)
    {
        system.on_moved -= on_moved;
        system.on_failed_move -= on_failed_move;
    }

    public override void on_view_found(BoardTransform component, BoardTransformView view)
    {
        view.init(component);
    }

    private void on_moved(IBoard board, IEntity entity, Vector2Int last_pos, Vector2Int dir)
    {
        BoardTransformView view = find_view(entity.transform);
        if (view != null)
            view.on_moved(board, last_pos, dir);

    }

    private void on_failed_move(IBoard board, IEntity entity, Vector2Int target_pos, Vector2Int dir)
    {
        BoardTransformView view = find_view(entity.transform);
        if (view != null)
            view.on_failed_move(board, target_pos, dir);
    }
}
