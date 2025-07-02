using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface ICardManager
{
    public event Action<Card> on_card_drawn, on_card_removed;
    public void refill_draw_pile();
    public void shuffle();
    public Card draw();
    public List<Card> draw(int count);
    public void add_to_hand(Card card);
    public void remove_from_hand(Card card);
    public void remove_from_hand(int idx);
    public int count { get; }
    public int max_count { get; }
}


public class CardManager : ICardManager
{
    public event Action<Card> on_card_drawn, on_card_removed;
    private readonly List<Card> deck;
    private List<Card> hand = new();
    private List<Card> draw_pile;
    public int max_count { get; private set; } = 6;

    public CardManager(List<Card> deck)
    {
        this.deck = deck;
        refill_draw_pile();
    }

    public void refill_draw_pile()
    {
        draw_pile = deck.Select(card => card.clone()).ToList();
        shuffle();
    }

    public void shuffle()
    {
        draw_pile = draw_pile.OrderBy(x => Locator.random.Next()).Take(draw_pile.Count).ToList();
    }

    public Card draw()
    {
        if (count >= max_count)
            return null;
            
        if (draw_pile.Count == 0)
            refill_draw_pile();

        Card card = draw_pile[0];
        hand.Add(card);
        draw_pile.RemoveAt(0);

        on_card_drawn?.Invoke(card);
        return card;
    }

    public List<Card> draw(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        List<Card> cards = new();
        for (int i = 0; i < count; i++)
            cards.Add(draw());
        return cards;
    }

    public void add_to_hand(Card card)
    {
        hand.Add(card);
        on_card_drawn?.Invoke(card);
    }

    public void remove_from_hand(Card card)
    {
        if (!hand.Contains(card))
            return;

        hand.Remove(card);
        on_card_removed?.Invoke(card);
    }

    public void remove_from_hand(int idx)
    {
        if (0 <= idx && idx < count)
            remove_from_hand(hand[idx]);
    }

    public int count
    {
        get { return hand.Count(); }
    }
}
