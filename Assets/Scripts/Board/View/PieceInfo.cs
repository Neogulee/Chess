using System.Collections.Generic;
using UnityEngine;



namespace Board
{
    [CreateAssetMenu(fileName = "PieceInfo", menuName = "Scriptable Objects/PieceInfo")]
    public class PieceInfo : ScriptableObject
    {
        public string piece_name;
        public Sprite white_sprite, black_sprite;
        public List<Vector2Int> moves;
    }
}
