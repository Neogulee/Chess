using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;


public class CardManagerView : MonoBehaviour
{
    // The selected card is lifted out of the hand instead of being scaled up (a fraction of the card height).
    [SerializeField]
    private float highlight_raise = 0.12f, highlight_scale = 1.0f;

    private GridPositioner positioner;

    private readonly List<GameObject> hand = new();
    private GameObject highlighted = null;

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();
        positioner.element_size = FactoryLocator.card_object_factory.card_size;
        
        StageLocator.event_manager.register<CardSelectedEvent>(on_card_selected);
    }

    public void init(ICardManager card_manager)
    {
        card_manager.on_card_drawn += on_drawn;
        card_manager.on_card_removed += on_card_removed;
    }

    public GameObject find_card_object(Card card)
    {
        foreach (GameObject card_object in hand)
            if (card_object != null && card_object.GetComponent<CardView>()?.card == card)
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
        positioner.count = new Vector2Int(hand.Count, 1);
        Vector3 target = positioner.get_pos(idx, true);
        if (card == highlighted)
            target.y += positioner.element_size.y * highlight_raise;

        Vector3 new_pos = card.transform.localPosition;
        new_pos.z = -idx;
        card.transform.localPosition = new_pos;

        card.transform.DOLocalMove(target, 0.3f).SetEase(Ease.OutCubic);
        card.GetComponent<SortingGroup>().sortingOrder = card == highlighted ? hand.Count + 100 : idx;
    }

    private void set_card_highlight(Card card, bool enabled)
    {
        GameObject card_object = find_card_object(card);
        if (card_object == null)
            return;
            
        if (enabled)
            highlighted = card_object;
        else if (highlighted == card_object)
            highlighted = null;

        card_object.transform.localScale = enabled ? new Vector3(highlight_scale, highlight_scale, 1.0f) : Vector3.one;
        int idx = hand.IndexOf(card_object);
        if (idx >= 0)
            reposition_hand(card_object, idx);
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        set_card_highlight(param.last_card, false);
        set_card_highlight(param.card, true);
    }

    private void on_card_removed(Card card)
    {
        GameObject target = find_card_object(card);
        if (target != null) {
            if (highlighted == target)
                highlighted = null;
            hand.Remove(target);
            Destroy(target);
            StageLocator.event_manager.notify(new CardObjectRemovedEvent(card));
        }
            
        reposition_all();
    }

    private void on_drawn(Card card)
    {
        GameObject card_object = FactoryLocator.card_object_factory.create(card);
        // Keep the prefab's local scale; with worldPositionStays the card picks up a scale that
        // compensates for the canvas, and the highlight reset to Vector3.one then shrinks it for good.
        card_object.transform.SetParent(transform, false);
        card_object.transform.position = new Vector3(Screen.width, Screen.height) / 2.0f;
        hand.Add(card_object);
        reposition_all();
    }
}
