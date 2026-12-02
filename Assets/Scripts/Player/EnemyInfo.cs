using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyInfo", menuName = "Scriptable Objects/EnemyInfo")]
public class EnemyInfo : ScriptableObject
{
    public List<PieceCardData> deck;
    // The enemy commander's HP for its stage. Tuned with DotNetTests/Chess.Sim.
    public int hp = 5;
}
