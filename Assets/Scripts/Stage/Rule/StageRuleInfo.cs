using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Board;
using UnityEngine;


[CreateAssetMenu(fileName = "StageRuleInfo", menuName = "Scriptable Objects/StageRuleInfo")]
public class StageRuleInfo : ScriptableObject
{
    public string rule_name, description;
}