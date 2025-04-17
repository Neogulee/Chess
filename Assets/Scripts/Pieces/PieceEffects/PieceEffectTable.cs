using System;
using System.Collections.Generic;
using UnityEngine;



[Serializable]
public struct PieceEffectData
{
    [SerializeReference]
    public IPieceEffect piece_effect;
    public int value;
}


[CreateAssetMenu(fileName = "PieceEffectTable", menuName = "Scriptable Objects/PieceEffectTable")]
public class PieceEffectTable : ScriptableObject
{
    public List<PieceEffectData> effects = new();
}