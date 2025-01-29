using UnityEngine;


public class CardView : MonoBehaviour
{
    public Card card { get; private set; }
    public virtual void init(Card card)
    {
        this.card = card;
    }

    void OnMouseEnter()
    {
        Locator.event_manager.notify(new CardMouseEnterEvent(card));
    }
    
    void OnMouseExit()
    {
        Locator.event_manager.notify(new CardMouseExitEvent(card));
    }

    void OnMouseDown()
    {
        Locator.event_manager.notify(new CardClickEvent(card));
    }
}
