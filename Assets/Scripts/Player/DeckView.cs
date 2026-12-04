using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;


public class DeckView : MonoBehaviour
{
    private GridLayoutGroup layout;
    private GameObject background, viewport;
    private readonly List<GameObject> cards = new();
    private bool is_enabled = false;
    private LayoutResizer layout_resizer;

    void Awake()
    {
        viewport = transform.Find("Viewport").gameObject;
        layout = viewport.transform.Find("Layout").GetComponent<GridLayoutGroup>();
        layout_resizer = layout.GetComponent<LayoutResizer>();
        background = transform.Find("Background").gameObject;
        background.SetActive(false);
        viewport.SetActive(false);
    }
    
    public void toggle()
    {
        is_enabled ^= true;

        if (is_enabled)
            show_cards();
        else
            remove_cards();
    }

    public void show_cards()
    {
        IDeck deck = Locator.deck;

        background.SetActive(true);
        viewport.SetActive(true);
        for (int i = 0; i < deck.count; i++)
        {
            GameObject card_object = FactoryLocator.card_object_factory.create(deck.get_card(i));
            card_object.GetComponent<CardView>().click_enabled = false;
            cards.Add(card_object);
            card_object.transform.SetParent(layout.transform, false);

            SortingGroup sorting_group = card_object.GetComponent<SortingGroup>();
            sorting_group.sortingOrder = 5;
        }
        layout_resizer.resize();
    }
    
    public void remove_cards()
    {
        background.SetActive(false);
        viewport.SetActive(false);
        foreach (GameObject card in cards)
            Destroy(card);
        cards.Clear();
    }
}
