using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;


public static class StageRulePool
{
    private const string INFOS_PATH = "Infos/StageRules";

    public readonly static List<IStageRule> rules;
    private static ResourcePool<StageRuleInfo, IStageRule> resource_pool = new(INFOS_PATH);

    static StageRulePool()
    {
        rules = resource_pool.get_infos()
                .Select(info => resource_pool.get_type(info))
                .Where(type => type is not null && type != typeof(DamageOnPieceDestroyedRule))
                .Select(type => (IStageRule)Activator.CreateInstance(type))
                .ToList();
    }

    public static StageRuleInfo get_info(IStageRule rule)
    {
        return resource_pool.get_info(rule.GetType());
    }
}