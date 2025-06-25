using UnityEngine;


[CreateAssetMenu(fileName = "SpellInfo", menuName = "Scriptable Objects/SpellInfo")]
public class SpellInfo : ScriptableObject
{
    public string spell_name;
    public string description;
    public Sprite sprite;
}