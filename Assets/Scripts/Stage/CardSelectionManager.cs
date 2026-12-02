// Tracks which card is hovered and which is picked (clicked), and publishes the changes.
public class CardSelectionManager : SingletonCheckerMixin
{
    private readonly IEventManager events;
    private Card picked_card = null, entered_card = null, last_card = null;

    public CardSelectionManager(IEventManager events)
    {
        this.events = events;
        events.register<CardMouseEnteredEvent>(on_card_mouse_enter);
        events.register<CardMouseExitedEvent>(on_card_mouse_exit);
        events.register<CardClickedEvent>(on_card_click);
        events.register<CardObjectRemovedEvent>(on_card_removed);
    }

    private void set_picked_card(Card card)
    {
        picked_card = card;
        events.notify(new CardPickedEvent(card));
        notify_focus();
    }

    private void set_entered_card(Card card)
    {
        entered_card = card;
        if (picked_card is null)
            notify_focus();
    }

    private void notify_focus()
    {
        Card card = picked_card ?? entered_card;
        events.notify(new CardSelectedEvent(card, last_card));
        last_card = card;
    }

    private void on_card_mouse_enter(CardMouseEnteredEvent param)
    {
        set_entered_card(param.card);
    }

    private void on_card_mouse_exit(CardMouseExitedEvent param)
    {
        if (param.card == entered_card)
            set_entered_card(null);
    }

    private void on_card_click(CardClickedEvent param)
    {
        set_picked_card(param.card == picked_card ? null : param.card);
    }

    private void on_card_removed(CardObjectRemovedEvent param)
    {
        if (param.card == entered_card)
            set_entered_card(null);
        if (param.card == picked_card)
            set_picked_card(null);
    }
}
