using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface IDeck
{
    public List<Card> get_cards();
    public void add_card(Card card);
    public void add_cards(List<Card> cards);
}


public class Deck : IDeck
{
    private List<Card> cards = new();

    public List<Card> get_cards()
    {
        return cards.Select(x => x.clone()).ToList();
    }

    public void add_card(Card card)
    {
        cards.Add(card);
    }

    public void add_cards(List<Card> cards)
    {
        foreach (Card card in cards)
            cards.Add(card);
    }
}
