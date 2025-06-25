using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CardObjectFactory : MonoBehaviour
{
    [SerializeField]
    private GameObject piece_card_prefab, spell_card_prefab;
    public Vector2 card_size { get; private set; }
    void Awake()
    {
        FactoryLocator.card_object_factory = this;
        card_size = piece_card_prefab.GetComponent<Image>().rectTransform.sizeDelta;
    }

    public GameObject create(Card card)
    {
        if (card is PieceCard piece_card)
        {
            GameObject piece_card_object = Instantiate(piece_card_prefab);
            PieceCardView piece_card_view = piece_card_object.GetComponent<PieceCardView>();
            piece_card_view.init(piece_card);
            return piece_card_object;
        }
        else if (card is SpellCard spell_card) {
            GameObject spell_card_object = Instantiate(spell_card_prefab);
            SpellCardView spell_card_view = spell_card_object.GetComponent<SpellCardView>();
            spell_card_view.init(spell_card);
            return spell_card_object;
        }
        return null;
    }
}
