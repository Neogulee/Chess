using System.Linq;
using Board;


// Discards the hand, then hits as many random enemy pieces as cards were discarded.
public class MeteorSpell : Spell
{
    public override bool check_available(SpellContext context)
    {
        return true;
    }

    public override void use(SpellContext context)
    {
        IPlayer player = context.player;
        IStageState stage_state = context.stage_state;
        var targets = stage_state.board.get_entities<Piece>()
                .Where(entity => entity.get_component<Piece>().team != player.team)
                .ToList();

        ICardManager card_manager = stage_state.get_card_manager(player.team);
        int cnt = card_manager.count;
        while (card_manager.count > 0)
            card_manager.remove_from_hand(0);

        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        PieceContext spell_source = new(null, stage_state, context.turn_state);
        for (int i = 0; i < cnt && targets.Count > 0; i++)
        {
            IEntity target = targets[Locator.random.Next(targets.Count)];
            targets.Remove(target);
            piece_system.damage(spell_source, target);
        }
    }
}
