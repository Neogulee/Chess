using UnityEngine;


public class CardView : MonoBehaviour
{
    public Card card { get; private set; }
    public virtual void init(Card card)
    {
        this.card = card;
    }
}
