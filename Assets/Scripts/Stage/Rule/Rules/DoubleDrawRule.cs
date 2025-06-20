using System;
using Board;


public class DoubleDrawRule : StageRule
{
    public override void init(IStageState stage_state, Team target_team)
    {
        base.init(stage_state, target_team);
        
        StageLocator.event_manager.register<StartTurnEvent>(on_turn_started);
    }

    private void on_turn_started(StartTurnEvent param)
    {
        Team turn_on_team = param.turn_state.turn_on_team;
        if (target_team.HasFlag(turn_on_team)) {
            ICardManager card_manager = stage_state?.get_card_manager(turn_on_team);
            if (card_manager is null)
                return;
                
            card_manager.draw(1);
            if (card_manager.count > 0)
                card_manager.remove_from_hand(0);
        }
    }
}