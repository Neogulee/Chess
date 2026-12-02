using System.Collections;
using System.Collections.Generic;


public interface IHandler
{
    // Handlers with a lower priority run first.
    public int priority => 0;
}


// Keeps handlers ordered by priority. Handlers with the same priority keep their insertion order,
// and several instances of the same handler type can coexist.
public class HandlerManager<T> : IEnumerable<T> where T : IHandler
{
    private readonly List<T> handlers = new();

    public HandlerManager() { }

    public HandlerManager(IEnumerable<T> collection)
    {
        foreach (T handler in collection)
            add(handler);
    }

    public void add(T handler)
    {
        int priority = handler.priority;
        int idx = handlers.FindLastIndex(x => x.priority <= priority);
        handlers.Insert(idx + 1, handler);
    }

    public bool remove(T handler)
    {
        return handlers.Remove(handler);
    }

    public IEnumerator<T> GetEnumerator() => handlers.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
