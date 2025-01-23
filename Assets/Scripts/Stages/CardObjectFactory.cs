using System.Collections.Generic;
using UnityEngine;


public class CardObjectFactory : MonoBehaviour
{
    [SerializeField]
    private GameObject piece_card_prefab = null;
    public GameObject create(Card card)
    {
        if (card is PieceCard piece_card) {
            GameObject piece_card_object = Instantiate(piece_card_prefab);
            PieceCardView piece_card_view = piece_card_object.GetComponent<PieceCardView>();
            piece_card_view.init(piece_card.piece.info);
            // foreach (PieceEffect effect in effects)
            //     piece.apply_effect(effect);    
            return piece_card_object;
        }
        return null;
    }
}
