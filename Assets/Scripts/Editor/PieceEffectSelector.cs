using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;


[CustomPropertyDrawer(typeof(IPieceEffect))]
public class PieceEffectSelector : PropertyDrawer
{
    private PieceEffectPool piece_effect_pool = new();
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var types = piece_effect_pool.piece_effect_types ?? new();
        Type last_type = property.managedReferenceValue?.GetType();

        int idx = types.FindIndex(x => x == last_type);
        idx = idx < 0 ? 0 : idx;
        idx = EditorGUI.Popup(position, idx, types.Select(x => x.Name).ToArray());

        if (last_type != types[idx]) {
            property.managedReferenceValue = FactoryLocator.piece_effect_factory.create(types[idx]);
            property.serializedObject.ApplyModifiedProperties();
        }
        EditorGUI.EndProperty();
    }
}