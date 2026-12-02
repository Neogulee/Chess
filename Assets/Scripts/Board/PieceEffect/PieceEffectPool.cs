using System;
using System.Collections.Generic;


namespace Board.PieceEffect
{
    public static class PieceEffectPool
    {
        private const string INFOS_PATH = "Infos/PieceEffects";
        private static readonly ResourcePool<PieceEffectInfo, IPieceEffect> resource_pool = new(INFOS_PATH);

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
