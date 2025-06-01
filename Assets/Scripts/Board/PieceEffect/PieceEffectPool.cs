using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;


namespace Board.PieceEffect
{
    public static class PieceEffectPool
    {
        private const string INFOS_PATH = "Infos/PieceEffects";

        public static readonly List<Type> piece_effect_types;
        public static readonly List<PieceEffectInfo> piece_effect_infos;

        private static readonly Dictionary<Type, PieceEffectInfo> infos_dict = new();
        private static readonly Dictionary<string, Type> str_to_type = new();
        
        static PieceEffectPool()
        {
            piece_effect_types = Assembly.GetExecutingAssembly().GetTypes()
                    .Where(type => typeof(IPieceEffect).IsAssignableFrom(type) &&
                                   !type.IsInterface &&
                                   !type.IsAbstract)
                    .ToList();
            piece_effect_infos = Resources.LoadAll<PieceEffectInfo>(INFOS_PATH).ToList();


            foreach (Type type in piece_effect_types)
                str_to_type[type.Name] = type;

            foreach (var info in piece_effect_infos)
            {
                str_to_type.TryGetValue(info.name, out Type type);
                if (type is not null)
                    infos_dict[str_to_type[info.name]] = info;
            }
        }

        public static PieceEffectInfo get_info(Type type)
        {
            return infos_dict[type];
        }

        public static PieceEffectInfo get_info<T>()
        {
            return get_info(typeof(T));
        }
    
        public static Type get_type(PieceEffectInfo info)
        {
            return str_to_type[info.name];
        }
    }
}