using System;
using System.Collections.Generic;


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
        Type event_type = typeof(T);
        if (!events.ContainsKey(event_type))
            events[event_type] = new();

        events[event_type].Add(action);
    }

    public void unregister<T>(Action<T> action) where T : IEventParam
    {
        Type event_type = typeof(T);
        if (events.ContainsKey(event_type))
            events[event_type].Remove(action);
    }

    public void notify<T>(T event_param) where T : IEventParam
    {
        Type event_type = event_param.GetType();
        if (!events.ContainsKey(event_type))
            return;

        foreach (Action<T> action in events[event_type])
            if (action is not null)
                action(event_param);
    }

    public void clear()
    {
        events.Clear();
    }
}