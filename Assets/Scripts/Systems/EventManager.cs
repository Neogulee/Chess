using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public interface IEventManager
{
    public void register<Param>(Action<IEventParam> action, bool is_scene_event=true);
    public void unregister(Type event_type, Action<IEventParam> action);
    public void unregister<Param>(Action<IEventParam> action);
    public void notify(IEventParam event_param);
}


public class EventManager: IEventManager
{
    private Dictionary<Type, List<Action<IEventParam>>> events = new();
    private List<(Type, Action<IEventParam>)> scene_events = new();

    public EventManager()
    {
        SceneManager.sceneUnloaded += on_scene_unloaded;
    }

    public void register<Param>(Action<IEventParam> action, bool is_scene_event=true)
    {
        Type event_type = typeof(Param);
        if (!events.ContainsKey(event_type))
            events[event_type] = new();

        events[event_type].Add(action);
        if (is_scene_event)
            scene_events.Add((event_type, action));
    }

    public void unregister(Type event_type, Action<IEventParam> action)
    {
        if (events.ContainsKey(event_type))
            events[event_type].Remove(action);
    }

    public void unregister<Param>(Action<IEventParam> action)
    {
        unregister(typeof(Param), action);
    }

    public void notify(IEventParam event_param)
    {
        Type event_type = event_param.GetType();
        if (!events.ContainsKey(event_type))
            return;
            
        foreach (Action<IEventParam> action in events[event_type])
            action(event_param);
    }

    private void on_scene_unloaded(Scene scene)
    {
        foreach (var (event_type, action) in scene_events)
            unregister(event_type, action);
    }
}