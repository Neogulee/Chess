using System;
using System.Collections.Generic;
using Board.PieceEffect;


namespace Board
{
    public interface ISystem { }


    public interface ISystemManager
    {
        public IBoard board { get; }
        public event Action on_turn_started, on_turn_ended;
        public void start_turn(IStageState stage_state, ITurnState turn_state);
        public void end_turn(IStageState stage_state, ITurnState turn_state);
        public void late_init();
        public T get_system<T>() where T : ISystem;
        public PieceFactory piece_factory { get; }
    }


    public class SystemManager : ISystemManager
    {
        public event Action on_turn_started, on_turn_ended;
        public IBoard board { get; private set; }

        private readonly List<ISystem> systems = new();
        private readonly PieceSystem piece_system;
        private readonly PieceEffectSystem piece_effect_system;
        private readonly PieceHandlerSystem piece_handler_system;
        private readonly PlacementSystem placement_system;
        private readonly TransformSystem transform_system;
        private readonly EntitySystem entity_system;
        public PieceFactory piece_factory { get; }
        private readonly PieceEffectFactory piece_effect_factory;

        public SystemManager(IBoard board)
        {
            this.board = board;
            piece_handler_system = new();
            transform_system = new();
            entity_system = new(board);
            piece_system = new(entity_system, transform_system, piece_handler_system);
            piece_effect_factory = new(this);
            piece_effect_system = new(piece_effect_factory);
            piece_factory = new(entity_system, piece_effect_system);
            placement_system = new(piece_effect_factory);

            systems.Add(piece_system);
            systems.Add(piece_effect_system);
            systems.Add(piece_handler_system);
            systems.Add(placement_system);
            systems.Add(transform_system);
            systems.Add(entity_system);
        }

        // Binds the views to this board. Simulations skip this and run without views.
        public void late_init()
        {
            ComponentHandlerRegister.register(this);
        }

        public T get_system<T>() where T : ISystem
        {
            return (T)get_system(typeof(T));
        }
        
        public ISystem get_system(Type type)
        {
            return systems.Find(system => system.GetType() == type);
        }

        public void start_turn(IStageState stage_state, ITurnState turn_state)
        {
            piece_factory.update(stage_state, turn_state);
            on_turn_started?.Invoke();
        }

        public void end_turn(IStageState stage_state, ITurnState turn_state)
        {
            piece_system.update(stage_state, turn_state);
            on_turn_ended?.Invoke();
        }
    }
}