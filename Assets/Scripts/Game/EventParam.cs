using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IEventParam
{  

}

public abstract class CardEvent : IEventParam
{
    public Card card;
    public CardEvent(Card card) { this.card = card; }
}

public class CardObjectRemovedEvent : CardEvent
{
    public CardObjectRemovedEvent(Card card) : base(card) { }
}

public class CardMouseEnteredEvent : CardEvent
{
    public CardMouseEnteredEvent(Card card) : base(card) { }
}

public class CardMouseExitedEvent : CardEvent
{
    public CardMouseExitedEvent(Card card) : base(card) { }
}

public class CardClickedEvent : CardEvent
{
    public CardClickedEvent(Card card) : base(card) { }
}

public class CardSelectedEvent : CardEvent
{
    public Card last_card;
    public CardSelectedEvent(Card card, Card last_card) : base(card)
    {
        this.last_card = last_card;
    }
}

public abstract class SquareEvent : IEventParam
{
    public Vector2Int pos;
    public SquareEvent(Vector2Int pos) { this.pos = pos; }
}

public class SquareClickedEvent : SquareEvent
{
    public SquareClickedEvent(Vector2Int pos) : base(pos) { }
}

public class SquareMouseEnteredEvent : SquareEvent
{
    public SquareMouseEnteredEvent(Vector2Int pos) : base(pos) { }
}

public class SquareMouseExitedEvent : SquareEvent
{
    public SquareMouseExitedEvent(Vector2Int pos) : base(pos) { }
}

public class StartTurnEvent : IEventParam
{
    public ITurnState turn_state;
        
    public StartTurnEvent(ITurnState turn_state)
    {
        this.turn_state = turn_state;
    }
}

public class EndTurnEvent : IEventParam { }
public class LoadSceneEvent : IEventParam { }