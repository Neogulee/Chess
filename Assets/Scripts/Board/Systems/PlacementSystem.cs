using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Board.PieceEffect;


namespace Board
{
    public class PlacementSystem : ISystem
    {
        PieceEffectFactory piece_effect_factory;
        public PlacementSystem(PieceEffectFactory piece_effect_factory)
        {
            this.piece_effect_factory = piece_effect_factory;
        }

        public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, Team team, HandlerManager<IPrePlacementHandler> handlers)
        {
            List<Vector2Int> positions = new();
            int back_rank = board.get_back_rank(team);
            int dir = board.get_dir(team);
            int ranks = Math.Max(1, board.rules.placement_ranks);
            for (int r = 0; r < ranks; r++)
                for (int x = 0; x < board.width; x++)
                    positions.Add(new(x, back_rank + r * dir));

            foreach (var handler in handlers)
                handler.on_pre_placement(board, team, ref positions);

            return positions.Distinct().Where(x => board.is_available_pos(x)).ToList();
        }

        public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, Team team, List<PieceEffectInfo> effect_infos)
        {
            List<IPieceEffect> piece_effects = effect_infos.Select(info => piece_effect_factory.create(info)).ToList();
            return get_placable_pos(
                board,
                team,
                new HandlerManager<IPrePlacementHandler>(piece_effects.OfType<IPrePlacementHandler>())
            );
        }
    }
}