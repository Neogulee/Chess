using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;


public class VFXFactory : MonoBehaviour
{
    void Awake()
    {
        transform.position = Vector3.zero;
        FactoryLocator.vfx_factory = this;
    }

    IEnumerator destroy_vfx(GameObject vfx_object, float duration)
    {
        yield return new WaitForSeconds(duration);
        Destroy(vfx_object);
    }

    public VisualEffect create(VisualEffect vfx, Transform parent=null, float duration = 5.0f)
    {
        GameObject game_object = Instantiate(vfx.gameObject, parent is null ? transform : parent);
        game_object.transform.position = vfx.transform.position;
        VisualEffect new_vfx = game_object.GetComponent<VisualEffect>();
        new_vfx.Play();
        if (duration != -1.0f)
            StartCoroutine(destroy_vfx(game_object, duration));
        return new_vfx;
    }
    
    public VisualEffect create(VisualEffectAsset vfx_asset, Transform parent=null, float duration = 5.0f)
    {
        GameObject game_object = new("VFX", new Type[]{ typeof(VisualEffect) });
        game_object.transform.parent = parent is null ? transform : parent;
        game_object.transform.localPosition = Vector3.zero;
        VisualEffect new_vfx = game_object.GetComponent<VisualEffect>();
        new_vfx.visualEffectAsset = vfx_asset;
        new_vfx.Play();
        if (duration != -1.0f)
            StartCoroutine(destroy_vfx(game_object, duration));
        return new_vfx;
    }    
}
