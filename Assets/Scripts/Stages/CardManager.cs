using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface ICardManager
{
    public void init_deck(Deck deck);
    public void shuffle();
    public void draw(int count = 1);
    public void remove_from_hand(Card card);
}


public class CardManager : ICardManager
{
    private List<Card> hand = new(), cards;
    public CardManager()
    {
        Locator.card_manager = this;
    }

    public void init_deck(Deck deck)
    {
        cards = deck.get_cards();
        shuffle();
    }

    public void shuffle()
    {
        var random = new System.Random();
        cards = cards.OrderBy(x => random.Next()).Take(cards.Count).ToList();
    }

    public void draw(int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            if (cards.Count == 0)
                break;

            Card card = cards[0];
            hand.Add(card);
            cards.RemoveAt(0);
            Locator.event_manager.notify(new CardDrawEvent(card));
        }
    }

    public void remove_from_hand(Card card)
    {
        if (!hand.Contains(card))
            return;

        hand.Remove(card);
        Locator.event_manager.notify(new CardRemovedFromHandEvent(card));
    }
}
