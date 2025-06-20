using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;


public class ResourcePool<TInfo, TClass>
        where TInfo : ScriptableObject
{
    private readonly Dictionary<Type, TInfo> infos_dict = new();
    private readonly Dictionary<string, Type> str_to_type = new();
    private readonly List<TInfo> infos;

    public ResourcePool(string info_path)
    {
        var types = Assembly.GetExecutingAssembly().GetTypes()
                .Where(type => typeof(TClass).IsAssignableFrom(type) &&
                                !type.IsInterface &&
                                !type.IsAbstract);

        infos = Resources.LoadAll<TInfo>(info_path).ToList();

        foreach (Type type in types)
            str_to_type[type.Name] = type;

        foreach (TInfo info in infos)
        {
            str_to_type.TryGetValue(info.name, out Type type);
            if (type is not null)
                infos_dict[str_to_type[info.name]] = info;
        }
    }

    public TInfo get_info(Type type)
    {
        return infos_dict.ContainsKey(type) ? infos_dict[type] : null;
    }

    public TInfo get_info<T>()
    {
        return get_info(typeof(T));
    }

    public List<TInfo> get_infos()
    {
        return infos;
    }

    public Type get_type(TInfo info)
    {
        return str_to_type[info.name];
    }
}