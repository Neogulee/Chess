using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;


namespace Board
{
    public class EntitySystem : ISystem
    {
        public event Action<IEntity> on_entity_destroyed;

        private Dictionary<Type, IComponentHandler> handlers = new();
        private IBoard board;
        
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
            on_entity_destroyed?.Invoke(entity);
        }
        
        public void add_component(IEntity entity, IComponent component)
        {
            entity.add_component(component);
            handlers[component.GetType()]?.register(entity, component);
        }

        public void register_handler(Type type, IComponentHandler handler)
        {
            if (!typeof(IComponent).IsAssignableFrom(type))
                throw new ArgumentException();

            handlers.Add(type, handler);
        }
        
        public void remove_handler(Type type)
        {
            if (!typeof(IComponent).IsAssignableFrom(type))
                throw new ArgumentException();
                
            handlers.Remove(type);
        }
    }
}
