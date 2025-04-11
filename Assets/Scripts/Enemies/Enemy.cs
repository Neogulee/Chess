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
        Locator.players[Team.BLACK] = this;
        foreach (PieceInfo piece_info in info.deck)
            cards.Add(new PieceCard(piece_info));
            
        init_cards();
    }

    public void init_cards()
    {
        remains = cards;
        shuffle();
    }

    public void update()
    {
        if (Locator.stage_manager.turn_on_team == Team.WHITE)
            return;
            
        if (remains.Count == 0)
            init_cards();

        Card card = remains[0];
        remains.RemoveAt(0);
        
        List<Vector2Int> positions = Locator.board.get_placable_pos(Team.BLACK);
        if (positions.Count == 0)
            return;
            
        Vector2Int pos = positions[Random.Range(0, positions.Count - 1)];
        Locator.piece_factory.create(((PieceCard)card).piece_info, pos, Team.BLACK, new List<IPieceEffect>());

        Locator.event_manager.notify(new EndTurnEvent());
    }

    public void shuffle()
    {
        var random = new System.Random();
        remains = remains.OrderBy(x => random.Next()).Take(remains.Count).ToList();
    }
}
