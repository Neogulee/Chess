using System;
using System.Collections.Generic;
using System.Linq;


public static class SpellPool
{
    private static ResourcePool<SpellInfo, ISpell> resource_pool = new("Infos/Spells");
    private static Dictionary<SpellInfo, ISpell> spells;

    static SpellPool()
    {
        spells = new(
            resource_pool.get_infos()
                .Select(info => (info, resource_pool.get_type(info)))
                .Where(x => x.Item2 is not null)
                .Select(x => new KeyValuePair<SpellInfo, ISpell>(
                    x.info, (ISpell)Activator.CreateInstance(x.Item2))
                )
        );
        
    }

    public static ISpell get(SpellInfo info)
    {
        return spells[info];
    }
}
