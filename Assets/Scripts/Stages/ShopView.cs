using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class ShopView : MonoBehaviour
{
    public IShop shop { get; private set; }

    [SerializeField]
    private PieceEffectTable effect_table;
    [SerializeField] 
    private List<PieceInfo> piece_infos;
    private GridPositioner positioner;
    private Dictionary<Card, GameObject> card_objects = new();

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();

        shop = new Shop(effect_table, piece_infos);
        shop.on_card_added += on_card_added;
        shop.on_card_removed += on_card_removed;
        shop.init_products();
        positioner.count = new Vector2Int(shop.cards.Count, 1);
        
        for (int i = 0; i < shop.cards.Count; i++)
            foo(i);
        Locator.event_manager.register<CardClickEvent>(on_card_click);
    }

    private void on_card_click(IEventParam param)
    {
        var args = (CardClickEvent)param;
        Card card = args.card;

        if (shop.has_card(card) && shop.can_buy(card))
            shop.buy(card);
    }

    private void on_card_added(Card card)
    {
        card_objects[card] = FactoryLocator.card_object_factory.create(card);
    }

    private void on_card_removed(Card card)
    {
        Destroy(card_objects[card]);
        card_objects.Remove(card);
    }

    private void foo(int idx)
    {
        Transform card_transform = card_objects[shop.cards[idx]].transform;
        positioner.element_size = card_transform.GetComponent<SpriteRenderer>().size;
        card_transform.position = positioner.get_pos(idx);
    }
}
