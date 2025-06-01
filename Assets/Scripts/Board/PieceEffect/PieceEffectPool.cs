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
    public interface IPieceEffectPool
    {
        public List<Type> piece_effect_types { get; }
        public List<PieceEffectInfo> piece_effect_infos { get; }
        public PieceEffectInfo get_info(Type type);
        public PieceEffectInfo get_info<T>();
        public Type get_type(PieceEffectInfo info);
    }


    public class PieceEffectPool : IPieceEffectPool
    {
        private const string INFOS_PATH = "Infos/PieceEffects";

        public List<Type> piece_effect_types { get; }
        public List<PieceEffectInfo> piece_effect_infos { get; }
        private readonly Dictionary<Type, PieceEffectInfo> infos_dict = new();
        private readonly Dictionary<string, Type> str_to_type = new();
        public PieceEffectPool()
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

        public PieceEffectInfo get_info(Type type)
        {
            return infos_dict[type];
        }

        public PieceEffectInfo get_info<T>()
        {
            return get_info(typeof(T));
        }
    
        public Type get_type(PieceEffectInfo info)
        {
            return str_to_type[info.name];
        }
    }
}