using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IEventParam
{  

}

public class CardDrawEvent : IEventParam
{
    public Card card;
    public CardDrawEvent(Card card) { this.card = card; }
}

public class CardRemovedFromHandEvent : IEventParam
{
    public Card card;
    public CardRemovedFromHandEvent(Card card) { this.card = card; }
}

public class CardMouseEnterEvent : IEventParam
{
    public Card card;
    public CardMouseEnterEvent(Card card) { this.card = card; }
}

public class CardMouseExitEvent : IEventParam
{
    public Card card;
    public CardMouseExitEvent(Card card) { this.card = card; }
}

public class CardClickEvent : IEventParam
{
    public Card card;
    public CardClickEvent(Card card) { this.card = card; }
}

public class SquareClickEvent : IEventParam
{
    public Vector2Int pos;
    public SquareClickEvent(Vector2Int pos) { this.pos = pos; }
}

public class StartTurnEvent : IEventParam { }
public class EndTurnEvent : IEventParam { }
public class LoadSceneEvent : IEventParam { }