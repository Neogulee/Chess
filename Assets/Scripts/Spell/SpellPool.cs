using System;
using System.Collections.Generic;
using System.Linq;


public static class SpellPool
{
    private static readonly ResourcePool<SpellInfo, ISpell> resource_pool = new("Infos/Spells");
    private static List<SpellInfo> infos;
    private static Dictionary<SpellInfo, ISpell> spells;

    static SpellPool()
    {
        infos = resource_pool.get_infos()
                .Where(x => resource_pool.get_type(x) is not null).ToList();

        spells = new(
            infos.Select(
                x => new KeyValuePair<SpellInfo, ISpell>(
                    x, (ISpell)Activator.CreateInstance(resource_pool.get_type(x))
                )
            )
        );

    }

    public static ISpell get(SpellInfo info)
    {
        return info != null && spells.TryGetValue(info, out ISpell spell) ? spell : null;
    }
    
    public static SpellInfo get_info(int idx)
    {
        return infos[idx];
    }

    public static int count
    {
        get { return spells.Count; }
    }
}
