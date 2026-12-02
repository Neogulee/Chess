using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;


public class CardManagerView : MonoBehaviour
{
    private GridPositioner positioner;

    private readonly List<GameObject> hand = new();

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

        Vector3 new_pos = card.transform.localPosition;
        new_pos.z = -idx;
        card.transform.localPosition = new_pos;

        card.transform.DOLocalMove(target, 0.3f).SetEase(Ease.OutCubic);
        card.GetComponent<SortingGroup>().sortingOrder = idx;
    }

    private void set_card_highlight(Card card, bool enabled)
    {
        GameObject card_object = find_card_object(card);
        if (card_object == null)
            return;
            
        SortingGroup sorting_group = card_object.GetComponent<SortingGroup>();
        if (enabled) {
            card_object.transform.localScale = new Vector3(1.25f, 1.25f, 1.0f);
            sorting_group.sortingOrder = hand.Count + 100;
        }
        else {
            card_object.transform.localScale = Vector3.one;
            sorting_group.sortingOrder = hand.IndexOf(card_object);
        }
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
            hand.Remove(target);
            Destroy(target);
            StageLocator.event_manager.notify(new CardObjectRemovedEvent(card));
        }
            
        reposition_all();
    }

    private void on_drawn(Card card)
    {
        GameObject card_object = FactoryLocator.card_object_factory.create(card);
        card_object.transform.SetParent(transform);
        card_object.transform.position = new Vector3(Screen.width, Screen.height) / 2.0f;
        hand.Add(card_object);
        reposition_all();
    }
}
