using Board;


public class DoubleDrawRule : StageRule
{
    public override void init(IStageState stage_state, Team target_team)
    {
        base.init(stage_state, target_team);
        stage_state.events.register<StartTurnEvent>(on_turn_started);
    }

    private void on_turn_started(StartTurnEvent param)
    {
        Team turn_on_team = param.turn_state.turn_on_team;
        if (!target_team.HasFlag(turn_on_team))
            return;

        ICardManager card_manager = stage_state.get_card_manager(turn_on_team);
        // Discard only if a card was actually drawn (the hand may be full).
        if (card_manager?.draw() is not null)
            card_manager.remove_from_hand(0);
    }
}
