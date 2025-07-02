using System.Linq;
using Board;
using UnityEngine;


public class CopySpell : TargetingSpell
{
    public CopySpell() : base(TargetTeam.ALL) { }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        if (!check_available(context))
            return;

        Piece piece = target.get_component<Piece>();
        ICardData card_data = new PieceCardData(
            piece.info,
            piece.effects.Select(x => x.info).ToList()
        );
        Card card = FactoryLocator.card_factory.create(card_data);
        context.stage_state.get_card_manager(context.player.team).add_to_hand(card);
    }
}