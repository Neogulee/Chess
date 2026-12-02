using Board;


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

// The card in focus changed: the clicked card, or the hovered card if none is clicked.
// Used for previews (descriptions, highlights).
public class CardSelectedEvent : CardEvent
{
    public Card last_card;
    public CardSelectedEvent(Card card, Card last_card) : base(card)
    {
        this.last_card = last_card;
    }
}

// The clicked (picked) card changed. Only a picked card can be played.
public class CardPickedEvent : CardEvent
{
    public CardPickedEvent(Card card) : base(card) { }
}

public class StartTurnEvent : IEventParam
{
    public ITurnState turn_state;

    public StartTurnEvent(ITurnState turn_state)
    {
        this.turn_state = turn_state;
    }
}

// A player asks to end its turn. The stage decides whether the request is valid.
public class EndTurnRequestedEvent : IEventParam
{
    public Team team;
    public EndTurnRequestedEvent(Team team) { this.team = team; }
}

// The turn actually ended and is being resolved.
public class EndTurnEvent : IEventParam
{
    public ITurnState turn_state;
    public EndTurnEvent(ITurnState turn_state) { this.turn_state = turn_state; }
}

public class UseCardEvent : IEventParam
{
    public Card card;
    public UseCardEvent(Card card)
    {
        this.card = card;
    }
}
