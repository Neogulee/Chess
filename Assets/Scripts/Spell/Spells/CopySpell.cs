using System.Linq;
using Board;


// Adds a card copying the target piece (including its effects) to the hand.
public class CopySpell : TargetingSpell
{
    public CopySpell() : base(TargetTeam.ALL) { }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        Piece piece = target.get_component<Piece>();
        ICardData card_data = new PieceCardData(
            piece.info,
            piece.effects.Select(x => x.info).ToList()
        );
        Card card = FactoryLocator.card_factory.create(card_data);
        context.stage_state.get_card_manager(context.player.team)?.add_to_hand(card);
    }
}
