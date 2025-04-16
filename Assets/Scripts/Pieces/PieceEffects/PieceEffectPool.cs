using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;


public class PieceEffectPool
{
    public readonly List<Type> piece_effect_types;
    public PieceEffectPool()
    {
        piece_effect_types = Assembly.GetExecutingAssembly().GetTypes()
                .Where(type => typeof(IPieceEffect).IsAssignableFrom(type) &&
                               !type.IsInterface &&
                               !type.IsAbstract)
                .ToList();
    }
}