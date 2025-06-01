using System.Collections.Generic;
using System.Linq;
using Board;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;


public class CardSelectionManager : SingletonCheckerMixin
{
    
    private Card selected_card = null, entered_card = null, last_card = null;

    public CardSelectionManager()
    {
        IEventManager event_manager = StageLocator.event_manager;
        event_manager.register<CardMouseEnteredEvent>(on_card_mouse_enter);
        event_manager.register<CardMouseExitedEvent>(on_card_mouse_exit);
        event_manager.register<CardClickedEvent>(on_card_click);
        event_manager.register<CardObjectRemovedEvent>(on_card_removed);
    }

    private void set_selected_card(Card card)
    {
        selected_card = card;
        notify();
    }

    private void set_entered_card(Card card)
    {
        entered_card = card;
        if (selected_card is null)
            notify();
    }

    private void notify()
    {
        Card card = selected_card ?? entered_card;
        StageLocator.event_manager.notify(new CardSelectedEvent(card, last_card));
        last_card = card;
    }

    private void on_card_mouse_enter(CardMouseEnteredEvent param)
    {
        set_entered_card(param.card);
    }
    
    private void on_card_mouse_exit(CardMouseExitedEvent param)
    {
        set_entered_card(null);
    }

    private void on_card_click(CardClickedEvent param)
    {
        set_selected_card(param.card == selected_card ? null : param.card);
    }

    private void on_card_removed(CardObjectRemovedEvent param)
    {
        if (param.card == entered_card)
            set_entered_card(null);
        if (param.card == selected_card)
            set_selected_card(null);
    }
}
