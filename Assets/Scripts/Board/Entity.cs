using System;
using System.Collections.Generic;


namespace Board
{
    public interface IComponent { }


    public interface IEntity
    {
        public BoardTransform transform { get; }
        public void add_component(IComponent component);
        public T get_component<T>() where T : IComponent;
        public IEnumerable<IComponent> get_components();
    }


    public class Entity : IEntity
    {
        public BoardTransform transform { get; } = new();
        private readonly Dictionary<Type, IComponent> components = new();

        public void add_component(IComponent component)
        {
            Type key = component.GetType();
            if (components.ContainsKey(key))
                throw new InvalidOperationException($"Component {key} already exists.");

            components[key] = component;
        }

        public T get_component<T>() where T : IComponent
        {
            return components.TryGetValue(typeof(T), out IComponent component) ? (T)component : default;
        }

        public IEnumerable<IComponent> get_components()
        {
            return components.Values;
        }
    }
}
