using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;


public class CardManagerView : MonoBehaviour
{
    private ICardManager card_manager = new CardManager();
    private List<GameObject> hand = new();
    private BoxCollider2D hand_bounds;
    void Awake()
    {
        hand_bounds = GetComponent<BoxCollider2D>();
        Locator.event_manager.register<CardDrawEvent>(on_draw);
        Locator.event_manager.register<CardRemovedFromHandEvent>(on_card_removed_from_hand);
        Locator.event_manager.register<CardMouseEnterEvent>(on_card_mouse_enter);
        Locator.event_manager.register<CardMouseExitEvent>(on_card_mouse_exit);
    }

    public GameObject find_card_object(Card card)
    {
        foreach (GameObject card_object in hand)
            if (card_object.GetComponent<CardView>().card == card)
                return card_object;
        return null;
    }

    public void reposition_all()
    {
        for (int i = 0; i < hand.Count; i++)
            reposition_hand(hand[i], i);        
    }

    public void reposition_hand(GameObject card, int idx)
    {
        Bounds bounds = hand_bounds.bounds;
        float left = bounds.min.x;
        float right = bounds.max.x;
        float y_pos = (bounds.max.y + bounds.min.y) / 2.0f;
        
        SpriteRenderer card_renderer = card.GetComponent<SpriteRenderer>();
        float width = Mathf.Min(card_renderer.size.x * hand.Count, right - left);
        Vector3 target = new Vector3(
            width / hand.Count * (idx - (hand.Count - 1) / 2.0f) + (right + left) / 2.0f,
            y_pos,
            -idx
        );

        Vector3 new_pos = card.transform.localPosition;
        new_pos.z = -idx;
        card.transform.localPosition = new_pos;
        card.transform.DOMove(target, 0.3f).SetEase(Ease.OutCubic);
        card.GetComponent<SortingGroup>().sortingOrder = idx;
    }

    private void set_card_highlight(GameObject card, bool enabled)
    {
        if (enabled) {
            card.transform.localScale = new Vector3(1.25f, 1.25f, 1.0f);
            card.GetComponent<SortingGroup>().sortingOrder = hand.Count + 100;
        }
        else {
            card.transform.localScale = Vector3.one;
            reposition_all();
        }
    }

    private void on_draw(IEventParam param)
    {
        CardDrawEvent args = (CardDrawEvent)param;
        GameObject card_object = Locator.card_object_factory.create(args.card);
        hand.Add(card_object);
        reposition_all();
    }

    public void on_card_removed_from_hand(IEventParam param)
    {
        CardRemovedFromHandEvent args = (CardRemovedFromHandEvent)param;
        GameObject target = find_card_object(args.card);
        if (target != null)
            hand.Remove(target);
            
        reposition_all();
    }

    private void on_card_mouse_enter(IEventParam param)
    {
        CardMouseEnterEvent args = (CardMouseEnterEvent)param;
        set_card_highlight(find_card_object(args.card), true);
    }
    
    private void on_card_mouse_exit(IEventParam param)
    {
        CardMouseExitEvent args = (CardMouseExitEvent)param;
        set_card_highlight(find_card_object(args.card), false);
    }
}
