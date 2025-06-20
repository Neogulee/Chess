using System;
using Board;
using Board.PieceEffect;


public class SleepRule : StageRule
    {
        private PieceEffectInfo sleep_effect = PieceEffectPool.get_info<SleepEffect>();
        public override void init(IStageState stage_state, Team target_team)
        {
            base.init(stage_state, target_team);

            foreach (Team team in target_team.split_flags())
                stage_state.get_card_manager(team).on_card_drawn += on_card_drawn;
        }

        private void on_card_drawn(Card card)
        {
            if (card is PieceCard piece_card)
                if (!piece_card.piece_effects.Contains(sleep_effect))
                    piece_card.add_effect(sleep_effect);
        }
    }