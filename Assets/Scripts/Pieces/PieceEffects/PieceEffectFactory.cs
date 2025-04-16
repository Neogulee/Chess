using System;
using System.Collections.Generic;
using UnityEngine;


public class PieceEffectFactory
{
    public IPieceEffect create(Type type)
    {
        if (type is null || !typeof(IPieceEffect).IsAssignableFrom(type))
            throw new Exception($"Effect '{type}' not found.");
        
        return (IPieceEffect)Activator.CreateInstance(type);
    }

    public IPieceEffect create<T>() where T : IPieceEffect
    {
        return create(typeof(T));
    }
}
