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
            int y = board.get_back_rank(team);
            for (int x = 0; x < board.width; x++)
                positions.Add(new(x, y));

            foreach (var handler in handlers)
                handler.on_pre_placement(board, team, ref positions);

            return positions.Where(x => board.is_available_pos(x)).ToList();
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