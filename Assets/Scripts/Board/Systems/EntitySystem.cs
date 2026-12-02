using System;
using System.Collections.Generic;


namespace Board
{
    public class EntitySystem : ISystem
    {
        public event Action<IEntity> on_entity_destroyed;

        private readonly Dictionary<Type, List<IComponentHandler>> handlers = new();
        private readonly IBoard board;

        public EntitySystem(IBoard board)
        {
            this.board = board;
        }

        public IEntity create(params IComponent[] components)
        {
            IEntity entity = new Entity();
            foreach (var component in components)
                add_component(entity, component);
            add_component(entity, entity.transform);
            board.add(entity);
            return entity;
        }

        public void destroy(IEntity entity)
        {
            board.remove(entity);
            foreach (IComponent component in entity.get_components())
                foreach (IComponentHandler handler in get_handlers(component.GetType()))
                    handler.remove(component);
            on_entity_destroyed?.Invoke(entity);
        }

        public void add_component(IEntity entity, IComponent component)
        {
            entity.add_component(component);
            foreach (IComponentHandler handler in get_handlers(component.GetType()))
                handler.register(entity, component);
        }

        public void register_handler(Type type, IComponentHandler handler)
        {
            if (!typeof(IComponent).IsAssignableFrom(type))
                throw new ArgumentException($"{type} is not a component type.", nameof(type));

            if (!handlers.TryGetValue(type, out var list))
                handlers[type] = list = new();
            list.Add(handler);
        }

        public void remove_handler(Type type, IComponentHandler handler)
        {
            if (handlers.TryGetValue(type, out var list))
                list.Remove(handler);
        }

        // Components without handlers are fine: e.g. simulations run without any views.
        private IReadOnlyList<IComponentHandler> get_handlers(Type type)
        {
            return handlers.TryGetValue(type, out var list) ? list.ToArray() : Array.Empty<IComponentHandler>();
        }
    }
}
