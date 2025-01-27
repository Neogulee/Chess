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
        // card_manager.init(Locator.deck);
        Locator.event_manager.register<CardDrawEvent>(on_draw);
        Locator.event_manager.register<CardRemovedFromHandEvent>(on_card_removed_from_hand);
        hand_bounds = GetComponent<BoxCollider2D>();
    }

    public void on_draw(IEventParam param)
    {
        CardDrawEvent args = (CardDrawEvent)param;
        GameObject card_object = Locator.card_object_factory.create(args.card);
        hand.Add(card_object);
        reposition_all();
    }

    public void on_card_removed_from_hand(IEventParam param)
    {
        CardDrawEvent args = (CardDrawEvent)param;
        foreach (GameObject card_object in hand)
        {
            if (card_object.GetComponent<Card>() == args.card) {
                hand.Remove(card_object);
                break;
            }
        }
        reposition_all();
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
            y_pos
        );

        card.transform.DOMove(target, 0.3f).SetEase(Ease.OutCubic);
        card.GetComponent<SortingGroup>().sortingOrder = idx;
    }
}
