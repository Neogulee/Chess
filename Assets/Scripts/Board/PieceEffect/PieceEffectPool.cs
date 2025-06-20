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
        private static ResourcePool<PieceEffectInfo, IPieceEffect> resource_pool = new(INFOS_PATH);
        
        public static PieceEffectInfo get_info(Type type)
        {
            return resource_pool.get_info(type);
        }

        public static PieceEffectInfo get_info<T>()
        {
            return resource_pool.get_info(typeof(T));
        }
        
        public static List<PieceEffectInfo> get_infos()
        {
            return resource_pool.get_infos();
        }

        public static Type get_type(PieceEffectInfo info)
        {
            return resource_pool.get_type(info);
        }
    }
}