using System;
using System.Collections.Generic;
using System.Linq;


public interface ICardManager
{
    public event Action<Card> on_card_drawn, on_card_removed;
    public IReadOnlyList<Card> hand { get; }
    public int count { get; }
    public int max_count { get; }
    public void refill_draw_pile();
    public void shuffle();
    // Returns null when the hand is full or there is nothing to draw.
    public Card draw();
    // Returns the cards actually drawn.
    public List<Card> draw(int count);
    // Returns false when the hand is full.
    public bool add_to_hand(Card card);
    public void remove_from_hand(Card card);
    public void remove_from_hand(int idx);
}


public class CardManager : ICardManager
{
    public event Action<Card> on_card_drawn, on_card_removed;
    private readonly List<Card> deck;
    private readonly List<Card> hand_cards = new();
    private List<Card> draw_pile = new();
    public int max_count { get; private set; } = 6;

    public IReadOnlyList<Card> hand => hand_cards;
    public int count => hand_cards.Count;

    public CardManager(List<Card> deck)
    {
        this.deck = deck ?? new List<Card>();
        refill_draw_pile();
    }

    public void refill_draw_pile()
    {
        draw_pile = deck.Select(card => card.clone()).ToList();
        shuffle();
    }

    public void shuffle()
    {
        draw_pile = draw_pile.OrderBy(x => Locator.random.Next()).ToList();
    }

    public Card draw()
    {
        if (count >= max_count)
            return null;

        if (draw_pile.Count == 0)
            refill_draw_pile();
        if (draw_pile.Count == 0)
            return null;

        Card card = draw_pile[0];
        draw_pile.RemoveAt(0);
        hand_cards.Add(card);

        on_card_drawn?.Invoke(card);
        return card;
    }

    public List<Card> draw(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        List<Card> cards = new();
        for (int i = 0; i < count; i++)
        {
            Card card = draw();
            if (card is null)
                break;
            cards.Add(card);
        }
        return cards;
    }

    public bool add_to_hand(Card card)
    {
        if (card is null || count >= max_count)
            return false;

        hand_cards.Add(card);
        on_card_drawn?.Invoke(card);
        return true;
    }

    public void remove_from_hand(Card card)
    {
        if (!hand_cards.Remove(card))
            return;

        on_card_removed?.Invoke(card);
    }

    public void remove_from_hand(int idx)
    {
        if (0 <= idx && idx < count)
            remove_from_hand(hand_cards[idx]);
    }
}


// A card manager that never holds cards. Used where cards do not matter (simulations).
public class NullCardManager : ICardManager
{
    public static readonly NullCardManager instance = new();

    public event Action<Card> on_card_drawn { add { } remove { } }
    public event Action<Card> on_card_removed { add { } remove { } }
    public IReadOnlyList<Card> hand => Array.Empty<Card>();
    public int count => 0;
    public int max_count => 0;
    public void refill_draw_pile() { }
    public void shuffle() { }
    public Card draw() => null;
    public List<Card> draw(int count) => new();
    public bool add_to_hand(Card card) => false;
    public void remove_from_hand(Card card) { }
    public void remove_from_hand(int idx) { }
}
