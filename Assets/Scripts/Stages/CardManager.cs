using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface ICardManager
{
    public void init_deck(Deck deck);
    public void shuffle();
    public void draw();
    public void remove_from_hand(Card card);
}


public class CardManager : ICardManager
{
    private List<Card> hand, cards;
    public void init_deck(Deck deck)
    {
        cards = deck.get_cards();
    }

    public void shuffle()
    {
        var random = new System.Random();
        cards = cards.OrderBy(x => random.Next()).Take(cards.Count).ToList();
    }

    public void draw()
    {
        hand.Add(cards[0]);
        cards.RemoveAt(0);
        Locator.event_manager.notify(new CardDrawEvent(cards[0]));
    }

    public void remove_from_hand(Card card)
    {
        if (!hand.Contains(card))
            return;

        hand.Remove(card);
        Locator.event_manager.notify(new CardRemovedFromHandEvent(card));
    }
}
