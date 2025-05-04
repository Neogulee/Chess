using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;


public class Enemy : Player
{
    private List<Card> cards = new(), remains = new();
    public Enemy(EnemyInfo info)
    {
        Locator.enemy = this;
        Locator.players[Team.BLACK] = this;
        foreach (CardData data in info.deck)
            cards.Add(FactoryLocator.card_factory.create(data));
            
        init_cards();
    }

    ~Enemy()
    {
        Locator.enemy = null;
        Locator.players[Team.BLACK] = null;
    }

    public void init_cards()
    {
        remains = cards;
        shuffle();
    }

    public void update()
    {
        IStageManager stage_manager = Locator.stage_manager;

        if (stage_manager.turn_on_team == Team.WHITE)
            return;
        
        while (stage_manager.remain_placements-- > 0)
        {
            if (remains.Count == 0)
                init_cards();

            Card card = remains[0];
            remains.RemoveAt(0);

            place_piece(card as PieceCard);
        }

        Locator.event_manager.notify(new EndTurnEvent());
    }

    public void place_piece(PieceCard piece_card)
    {
        var handlers = piece_card.get_handlers<IPrePlacementHandler>();
        List<Vector2Int> positions = Locator.board.get_placable_pos(handlers, Team.BLACK);
        if (positions.Count == 0)
            return;
            
        Vector2Int pos = positions[Random.Range(0, positions.Count - 1)];
        FactoryLocator.piece_factory.create(piece_card.piece_info, pos, Team.BLACK, piece_card.piece_effects);
    }

    public void shuffle()
    {
        var random = new System.Random();
        remains = remains.OrderBy(x => random.Next()).Take(remains.Count).ToList();
    }
}
