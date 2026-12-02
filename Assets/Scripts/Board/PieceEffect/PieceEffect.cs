namespace Board.PieceEffect
{
    public interface IPieceEffect
    {
        public PieceEffectInfo info { get; }
        // Copies the effect, including its state, and binds the copy to another system manager.
        public IPieceEffect clone(ISystemManager system_manager);
    }


    public abstract class PieceEffect : IPieceEffect
    {
        public PieceEffectInfo info { get; private set; }
        protected ISystemManager system_manager = null;

        public void init(PieceEffectInfo info, ISystemManager system_manager)
        {
            this.info = info;
            this.system_manager = system_manager;
        }

        public IPieceEffect clone(ISystemManager system_manager)
        {
            var new_effect = (PieceEffect)MemberwiseClone();
            new_effect.system_manager = system_manager;
            return new_effect;
        }
    }
}
