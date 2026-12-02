using System;


namespace Board.PieceEffect
{
    public class PieceEffectFactory
    {
        private readonly ISystemManager system_manager = null;

        // system_manager may be null when effects are only inspected (e.g. placement checks).
        public PieceEffectFactory(ISystemManager system_manager)
        {
            this.system_manager = system_manager;
        }

        public IPieceEffect create(PieceEffectInfo info)
        {
            Type type = PieceEffectPool.get_type(info);
            if (type is null || !typeof(PieceEffect).IsAssignableFrom(type))
                throw new ArgumentException($"Effect '{info?.name}' not found.", nameof(info));

            PieceEffect piece_effect = (PieceEffect)Activator.CreateInstance(type);
            piece_effect.init(info, system_manager);
            return piece_effect;
        }
    }
}
