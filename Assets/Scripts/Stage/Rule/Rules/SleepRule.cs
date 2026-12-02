using Board;
using Board.PieceEffect;


// The sleep given by SleepRule. A separate type so that it can coexist with a card's own SleepEffect.
public class EventSleepEffect : SleepEffect { }


public class SleepRule : StageRule
{
    private readonly PieceEffectInfo sleep_effect = PieceEffectPool.get_info<EventSleepEffect>();

    public override void init(IStageState stage_state, Team target_team)
    {
        base.init(stage_state, target_team);

        foreach (Team team in target_team.split_flags())
        {
            ICardManager card_manager = stage_state.get_card_manager(team);
            if (card_manager is not null)
                card_manager.on_card_drawn += on_card_drawn;
        }
    }

    private void on_card_drawn(Card card)
    {
        if (card is PieceCard piece_card)
            if (!piece_card.piece_effects.Contains(sleep_effect))
                piece_card.add_effect(sleep_effect);
    }
}