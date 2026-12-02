using System;
using System.Collections.Generic;
using UnityEngine;


public interface IEventParam { }


public interface IEventManager
{
    public void register<T>(Action<T> action) where T : IEventParam;
    public void unregister<T>(Action<T> action) where T : IEventParam;
    public void notify<T>(T event_param) where T : IEventParam;
    public void clear();
}


public class EventManager : IEventManager
{
    private readonly Dictionary<Type, List<Delegate>> events = new();

    public void register<T>(Action<T> action) where T : IEventParam
    {
        if (action is null)
            return;

        Type event_type = typeof(T);
        if (!events.TryGetValue(event_type, out var actions))
            events[event_type] = actions = new();

        actions.Add(action);
    }

    public void unregister<T>(Action<T> action) where T : IEventParam
    {
        if (events.TryGetValue(typeof(T), out var actions))
            actions.Remove(action);
    }

    public void notify<T>(T event_param) where T : IEventParam
    {
        // Handlers are keyed by the static type they registered with, so look up typeof(T).
        if (!events.TryGetValue(typeof(T), out var actions))
            return;

        // Iterate over a snapshot: handlers may register or unregister while being notified.
        foreach (Delegate action in actions.ToArray())
        {
            try
            {
                ((Action<T>)action)(event_param);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }

    public void clear()
    {
        events.Clear();
    }
}
