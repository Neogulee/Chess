using System.Collections.Generic;
using Board.PieceEffect;
using UnityEngine;



namespace Board
{
    public class PieceFactory
    {
        private EntitySystem entity_system;
        private PieceEffectSystem piece_effect_system;
        private IStageState stage_state;
        private ITurnState turn_state;
        
        public PieceFactory(EntitySystem entity_system, PieceEffectSystem piece_effect_system)
        {
            this.entity_system = entity_system;
            this.piece_effect_system = piece_effect_system;
        }

        public void update(IStageState stage_state, ITurnState turn_state)
        {
            this.stage_state = stage_state;
            this.turn_state = turn_state;
        }

        public IEntity create(PieceInfo piece_info, Vector2Int pos, Team team, List<PieceEffectInfo> effects)
        {
            Piece piece = new() {
                info = piece_info,
                team = team,
                target_team = team.get_opponent()
            };

            IEntity entity = entity_system.create(piece);
            entity.transform.pos = pos;
            
            piece_effect_system.apply_effect(new(entity, stage_state, turn_state), effects);
            return entity;
        }
    }
}
