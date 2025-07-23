using UnityEngine;
using UnityEngine.EventSystems;


public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public bool click_enabled = true;
    public Card card { get; private set; }

    public virtual void init(Card card)
    {
        this.card = card;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StageLocator.event_manager.notify(new CardMouseEnteredEvent(card));
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        StageLocator.event_manager.notify(new CardMouseExitedEvent(card));
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (click_enabled)
            StageLocator.event_manager.notify(new CardClickedEvent(card));
    }
}
