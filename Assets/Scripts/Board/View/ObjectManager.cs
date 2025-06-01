using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using UnityEngine;


public class ObjectManager
{
    public event Action<IEntity> on_object_added, on_object_removed;
    private Dictionary<IEntity, (GameObject game_object, EntityView view)> game_objects = new();

    public void init(EntitySystem entity_system)
    {
        entity_system.on_entity_destroyed += on_entity_destroyed;
    }

    public void add(IEntity entity, GameObject game_object)
    {
        game_objects[entity] = (game_object, game_object.GetComponent<EntityView>());
        on_object_added?.Invoke(entity);
    }

    public void remove(IEntity entity)
    {
        game_objects.Remove(entity);
        on_object_removed?.Invoke(entity);
    }

    public GameObject get(IEntity entity)
    {
        return game_objects.GetValueOrDefault(entity, (null, null)).game_object;
    }

    private void on_entity_destroyed(IEntity entity)
    {
        game_objects.TryGetValue(entity, out var item);
        if (item.game_object != null) {
            game_objects.Remove(entity);
            item.view.on_destroyed();
        }
    }
}
