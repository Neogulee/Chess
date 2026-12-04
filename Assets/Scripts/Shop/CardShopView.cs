using System.Collections.Generic;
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
    private CardSelectionManager card_selection_manager;
    private readonly Dictionary<Card, GameObject> card_objects = new();

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();
        positioner.element_size = FactoryLocator.card_object_factory.card_size;

        IEventManager events = StageLocator.event_manager;
        card_selection_manager = new CardSelectionManager(events);
        events.register<CardClickedEvent>(on_card_click);

        shop = new CardShop(piece_infos, Locator.inventory, Locator.deck);
        shop.on_card_added += on_card_added;
        shop.on_card_removed += on_card_removed;
        shop.init_products();
        positioner.count = new Vector2Int((shop.cards.Count + 1) / 2, 2);
    }

    // Start runs after every Awake, so the positioner has read its bounds by now.
    void Start()
    {
        for (int i = 0; i < shop.cards.Count; i++)
            place_card(i);
    }

    private void on_card_click(CardClickedEvent param)
    {
        if (shop.can_buy(param.card))
            shop.buy(param.card);
    }

    private void on_card_added(Card card)
    {
        GameObject card_object = FactoryLocator.card_object_factory.create(card);
        GameObject price_object = Instantiate(price_prefab, card_object.transform);
        price_object.GetComponent<TextMeshProUGUI>().text = shop.get_price(card).ToString();
        card_object.transform.SetParent(transform, false);
        card_objects[card] = card_object;
    }

    private void on_card_removed(Card card)
    {
        if (card_objects.Remove(card, out GameObject card_object))
            Destroy(card_object);
    }

    private void place_card(int idx)
    {
        Transform card_transform = card_objects[shop.cards[idx]].transform;
        card_transform.localPosition = positioner.get_pos(idx);
    }
}
