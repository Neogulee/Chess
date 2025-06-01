using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board
{
    public interface IComponent { }


    public interface IEntity
    {
        public BoardTransform transform { get; }
        public void add_component(IComponent component);
        public T get_component<T>() where T : IComponent;
    }


    public class Entity : IEntity
    {
        public BoardTransform transform { get; } = new();
        private readonly Dictionary<Type, IComponent> components = new();

        public void add_component(IComponent component)
        {
            Type key = component.GetType();
            if (components.ContainsKey(key))
                throw new Exception(string.Format("Component {0} already exists.", key.ToString()));

            components[key] = component;
        }

        public T get_component<T>() where T : IComponent
        {
            Type key = typeof(T);
            if (components.ContainsKey(key))
                return (T)components[key];
            return default;
        }
    }
}