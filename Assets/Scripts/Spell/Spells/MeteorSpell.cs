using System.Linq;
using Board;
using Board.PieceEffect;
using Unity.VisualScripting;
using UnityEngine;


public class MeteorSpell : Spell
{
    public MeteorSpell() : base() { }

    public override bool check_available(SpellContext context)
    {
        return true;
    }

    public override void use(SpellContext context)
    {
        IPlayer player = context.player;
        IStageState stage_state = context.stage_state;
        var entities = stage_state.board.get_entities()
                        .Select(entity => (entity, entity.get_component<Piece>()))
                        .NotNull()
                        .Where(x => x.Item2.team != player.team)
                        .Select(x => x.entity)
                        .ToList();

        ICardManager card_manager = stage_state.get_card_manager(player.team);
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();

        int cnt = 0;
        while (card_manager.count > 0)
        {
            card_manager.remove_from_hand(0);
            cnt++;
        }

        PieceContext piece_context = new PieceContext(
            null,
            stage_state,
            context.turn_state
        );
        for (int i = 0; i < cnt && entities.Count > 0; i++)
        {
            IEntity target = entities[Locator.random.Next(entities.Count)];
            piece_system.attack(piece_context, target);
            entities.Remove(target);
        }
    }
}