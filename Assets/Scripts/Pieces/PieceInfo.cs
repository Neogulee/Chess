using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "PieceInfo", menuName = "Scriptable Objects/PieceInfo")]
public class PieceInfo : ScriptableObject
{
    public string piece_name;
    public Sprite sprite;
    public List<Vector2Int> moves;
}
