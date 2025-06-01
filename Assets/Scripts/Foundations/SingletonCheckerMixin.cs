using System;
using System.Collections.Generic;
using UnityEngine;


// Logs may be inaccurately triggered due to garbage collection.
public class SingletonCheckerMixin
{
    private static Dictionary<Type, int> cnts = new();

    public SingletonCheckerMixin()
    {
        Type type = GetType();
        if (!cnts.ContainsKey(type))
            cnts[type] = 0;

        if (cnts[type]++ > 0)
            Debug.Log($"There are {cnts[type]} instances of {this}.");
    }

    ~SingletonCheckerMixin()
    {
        if (--cnts[GetType()] > 0)
            Debug.Log($"An instance of {this} was destroyed. {cnts[GetType()]} instances still remain.");
    }
}