using System.Collections.Generic;
using UnityEngine;


public interface IDeck
{
    public List<Card> get_cards();
}

public class Deck : IDeck
{
    List<Card> cards = new();
    public List<Card> get_cards()
    {
        return cards;
    }
}
