using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board
{
    public interface IComponentHandler
    {
        public void bind(ISystem system);
        public void register(IEntity entity, IComponent component);
        public void remove(IComponent component);
    };
    
    
    public interface IComponentHandler<TSystem, TComponent> : IComponentHandler
            where TSystem : ISystem
            where TComponent : IComponent
    {
        public void bind(TSystem system);
        public void register(IEntity entity, TComponent component);
        public void remove(TComponent component);
        void IComponentHandler.bind(ISystem system) { bind((TSystem)system); }
        void IComponentHandler.register(IEntity entity, IComponent component) { register(entity, (TComponent)component); }
        void IComponentHandler.remove(IComponent component) { remove((TComponent)component); }
    }
}