using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IEventParam
{  

}


public class CardDrawEvent : IEventParam
{
    public Card card;
    public CardDrawEvent(Card card)
    {
        this.card = card;
    }
}


public class CardRemovedFromHandEvent : IEventParam
{
    public Card card;
    public CardRemovedFromHandEvent(Card card)
    {
        this.card = card;
    }
}