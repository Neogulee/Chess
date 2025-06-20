using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using TMPro;
using UnityEngine;


public class StageRuleView : MonoBehaviour
{
    private TextMeshProUGUI text;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    public void init(IStageRuleManager stage_rule_manager)
    {
        string str = "";
        foreach (var rule in stage_rule_manager.get_rules())
        {
            var info = StageRulePool.get_info(rule);
            str += info.rule_name + "\n";
            str += info.description;
        }
        text.text = str;
    }
}
