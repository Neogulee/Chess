using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    [CreateAssetMenu(fileName = "PieceEffectInfo", menuName = "Scriptable Objects/PieceEffectInfo")]
    public class PieceEffectInfo : ScriptableObject
    {
        public string effect_name, description;
        public int value;
        public List<PieceInfo> excluded_pieces;
    }
}