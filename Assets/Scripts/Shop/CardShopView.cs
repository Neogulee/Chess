using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using TMPro;
using UnityEngine;


public class CardShopView : MonoBehaviour
{
    public ICardShop shop { get; private set; }
    [SerializeField] 
    private List<PieceInfo> piece_infos;
    [SerializeField]
    private GameObject price_prefab;
    private GridPositioner positioner;
    private Dictionary<Card, GameObject> card_objects = new();

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();
        positioner.element_size = FactoryLocator.card_object_factory.card_size;

        shop = new CardShop(piece_infos);
        shop.on_card_added += on_card_added;
        shop.on_card_removed += on_card_removed;
        shop.init_products();
        positioner.count = new Vector2Int((shop.cards.Count + 1) / 2, 2);
        
        StageLocator.event_manager.register<CardClickedEvent>(on_card_click);
        Invoke("init", 0.01f);
    }

    private void init()
    {
        for (int i = 0; i < shop.cards.Count; i++)
            place_card(i);
    }

    private void on_card_click(CardClickedEvent param)
    {
        Card card = param.card;

        if (shop.has_card(card) && shop.can_buy(card))
            shop.buy(card);
    }

    private void on_card_added(Card card)
    {
        GameObject card_object = FactoryLocator.card_object_factory.create(card);
        GameObject price_object = Instantiate(price_prefab, card_object.transform);
        price_object.GetComponent<TextMeshProUGUI>().text = shop.get_price(card).ToString();
        card_object.transform.SetParent(transform);
        card_objects[card] = card_object;
    }

    private void on_card_removed(Card card)
    {
        Destroy(card_objects[card]);
        card_objects.Remove(card);
    }

    private void place_card(int idx)
    {
        Transform card_transform = card_objects[shop.cards[idx]].transform;
        card_transform.localPosition = positioner.get_pos(idx);
    }
}
