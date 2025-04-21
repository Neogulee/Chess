using UnityEngine;
using UnityEngine.EventSystems;


public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Card card { get; private set; }
    public virtual void init(Card card)
    {
        this.card = card;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Locator.event_manager.notify(new CardMouseEnterEvent(card));
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        Locator.event_manager.notify(new CardMouseExitEvent(card));
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Locator.event_manager.notify(new CardClickEvent(card));
    }
}
