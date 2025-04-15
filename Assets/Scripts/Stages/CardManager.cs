using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface ICardManager
{
    public void init_deck(Deck deck);
    public void refill_draw_pile();
    public void shuffle();
    public void draw(int count = 1);
    public void remove_from_hand(Card card);
}


public class CardManager : ICardManager
{
    private Deck deck = null;
    private List<Card> hand = new(), draw_pile;
    public CardManager()
    {
        Locator.card_manager = this;
    }

    public void init_deck(Deck deck)
    {
        this.deck = deck;
        refill_draw_pile();
    }

    public void refill_draw_pile()
    {
        draw_pile = deck.get_cards();
        shuffle();
    }

    public void shuffle()
    {
        var random = new System.Random();
        draw_pile = draw_pile.OrderBy(x => random.Next()).Take(draw_pile.Count).ToList();
    }

    public void draw(int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            if (draw_pile.Count == 0)
                refill_draw_pile();

            Card card = draw_pile[0];
            hand.Add(card);
            draw_pile.RemoveAt(0);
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
