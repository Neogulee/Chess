using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    [CreateAssetMenu(fileName = "PieceEffectInfo", menuName = "Scriptable Objects/PieceEffectInfo")]
    public class PieceEffectInfo : ScriptableObject
    {
        public string effect_name, description;
        // Strength of the effect: used for prices, and negative values mark harmful effects.
        public int value;
        public List<PieceInfo> excluded_pieces;
        // False for effects that only rules grant (e.g. EventSleepEffect).
        public bool purchasable = true;
    }
}