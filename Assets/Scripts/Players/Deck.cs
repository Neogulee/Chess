using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface IDeck
{
    public event Action<Card> on_card_added, on_card_removed;
    public int count { get; }
    public Card get_card(int idx);
    public List<Card> get_cards();
    public void add_card(Card card);
    public void add_cards(List<Card> cards);
    public void remove_card(Card card);
}


public class Deck : IDeck
{
    public event Action<Card> on_card_added, on_card_removed;
    private List<Card> cards = new();

    public Card get_card(int idx)
    {
        return cards[idx].clone();
    }

    public List<Card> get_cards()
    {
        return cards.Select(x => x.clone()).ToList();
    }

    public void add_card(Card card)
    {
        cards.Add(card);
        on_card_added?.Invoke(card);
    }

    public void add_cards(List<Card> cards)
    {
        foreach (Card card in cards)
            add_card(card);
    }

    public void remove_card(Card card)
    {
        cards.Remove(card);
        on_card_removed?.Invoke(card);
    }
    
    public int count {
        get { return cards.Count; }
    }
}
