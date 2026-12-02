using System.Collections.Generic;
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
        // Rules without an info asset (e.g. DamageOnPieceDestroyedRule) are not shown.
        List<string> lines = new();
        foreach (var rule in stage_rule_manager.get_rules())
        {
            StageRuleInfo info = StageRulePool.get_info(rule);
            if (info != null)
                lines.Add(info.rule_name + "\n" + info.description);
        }
        text.text = string.Join("\n\n", lines);
    }
}
