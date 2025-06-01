using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;


public class DeckView : MonoBehaviour
{
    private GridPositioner positioner;
    private GameObject background;
    private List<GameObject> cards = new();
    private bool is_enabled = false;

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();
        background = transform.Find("Background").gameObject;
        background.SetActive(false);
        Invoke("init", 0.01f);
    }

    private void init()
    {
        positioner.element_size = FactoryLocator.card_object_factory.card_size;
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
        for (int i = 0; i < deck.count; i++)
        {
            GameObject card_object = FactoryLocator.card_object_factory.create(deck.get_card(i));
            cards.Add(card_object);
            card_object.transform.SetParent(transform);
            card_object.transform.localPosition = positioner.get_pos(i);

            SortingGroup sorting_group = card_object.GetComponent<SortingGroup>();
            sorting_group.sortingOrder = 5;
        }
    }
    
    public void remove_cards()
    {
        background.SetActive(false);
        foreach (GameObject card in cards)
            Destroy(card);
    }
}
