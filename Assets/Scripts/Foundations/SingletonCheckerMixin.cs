using System;
using System.Collections.Generic;
using UnityEngine;


// Logs may be inaccurately triggered due to garbage collection.
public class SingletonCheckerMixin
{
    private static readonly Dictionary<Type, int> cnts = new();
    private static readonly object cnts_lock = new();

    public SingletonCheckerMixin()
    {
        Type type = GetType();
        int cnt;
        lock (cnts_lock) {
            cnts.TryGetValue(type, out cnt);
            cnts[type] = ++cnt;
        }

        if (cnt > 1)
            Debug.Log($"There are {cnt} instances of {type.Name}.");
    }

    // Finalizers run on the GC thread, hence the lock.
    ~SingletonCheckerMixin()
    {
        lock (cnts_lock) {
            Type type = GetType();
            if (cnts.TryGetValue(type, out int cnt))
                cnts[type] = Math.Max(0, cnt - 1);
        }
    }
}