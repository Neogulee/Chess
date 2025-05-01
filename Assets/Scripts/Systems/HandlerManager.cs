using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Utils;


public interface IHandler
{
    // 낮은 순서
    public int priority { get; }    
}


public class HandlerManager<T> : IEnumerable where T : IHandler
{
    private readonly SortedSet<(int priority, T handler)> handlers;

    public HandlerManager() { handlers = new(); }
    
    public HandlerManager(IEnumerable<T> collection)
    {
        handlers = new(collection.Select(x => (x.priority, x)));
    }

    public void add(T handler)
    {
        handlers.Add((handler.priority, handler));
    }

    public void remove(T handler)
    {
        handlers.Remove((handler.priority, handler));
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerator<T> GetEnumerator()
    {
        return handlers.Select(x => x.handler).GetEnumerator();
    }
}