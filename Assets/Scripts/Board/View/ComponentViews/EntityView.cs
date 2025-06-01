using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using DG.Tweening;
using UnityEngine;
using UnityEngine.VFX;


public class EntityView : MonoBehaviour
{
    [SerializeField]
    private VisualEffect destroy_vfx = null;

    public void on_destroyed()
    {
        StageLocator.action_manager.enqueue(() =>
        {
            Invoke("destroy", 0.25f);
            return Task.CompletedTask;
        });
    }

    private void destroy()
    {
        FactoryLocator.vfx_factory.create(destroy_vfx); 
        Destroy(gameObject);
    }
}
