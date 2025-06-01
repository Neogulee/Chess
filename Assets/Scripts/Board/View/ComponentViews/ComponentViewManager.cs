using System.Collections.Generic;
using Board;
using UnityEngine;


public abstract class ComponentViewManager<TSystem, TComponent, TView> : IComponentHandler<TSystem, TComponent>
        where TSystem : ISystem
        where TComponent : IComponent
        where TView : MonoBehaviour
{
    private readonly Dictionary<TComponent, TView> views = new();
    private readonly Dictionary<TComponent, IEntity> entities = new();

    public ComponentViewManager()
    {
        ViewLocator.object_manager.on_object_added += on_object_added;
        ViewLocator.object_manager.on_object_removed += on_object_removed;
    }

    public abstract void bind(TSystem system);
    public abstract void unbind(TSystem system);
    public virtual void on_view_found(TComponent component, TView view) { }

    public void register(IEntity entity, TComponent component)
    {
        entities[component] = entity;
    }

    public void remove(TComponent component)
    {
        views.Remove(component);
        entities.Remove(component);
    }

    public TView find_view(TComponent component)
    {
        if (views.TryGetValue(component, out var view)) {
            if (view != null)
                return view;
            remove(component);
        }

        if (!entities.TryGetValue(component, out var entity) || entity is null)
            return null;

        var game_object = ViewLocator.object_manager.get(entity);
        if (game_object == null)
            return null;

        view = game_object.GetComponent<TView>();
        if (view == null)
            return null;

        on_view_found(component, view);
        return views[component] = view;
    }

    private void on_object_added(IEntity entity)
    {
        var component = entity.get_component<TComponent>();
        if (component is not null)
            find_view(component);
    }

    private void on_object_removed(IEntity entity)
    {
        var component = entity.get_component<TComponent>();
        if (component is not null)
            remove(entity.get_component<TComponent>());
    }
}
