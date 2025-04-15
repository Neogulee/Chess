using System.Collections.Generic;
using UnityEngine;


public class HPView : MonoBehaviour
{
    [SerializeField]
    private Team team;
    [SerializeField]
    private GameObject icon_prefab = null;

    private new BoxCollider2D collider;
    private IPlayer player;
    private List<GameObject> icons = new();
    void Awake()
    {
        Invoke("init", 0.02f);
    }

    private void init()
    {
        player = Locator.players[team];
        player.on_hp_changed += update_hp;
        collider = GetComponent<BoxCollider2D>();
        update_icon();
    }

    void OnDestroy()
    {
        player.on_hp_changed -= update_hp;
    }

    private void update_icon()
    {
        float left = collider.bounds.min.x;
        float right = collider.bounds.max.x;
        for (int i = 0; i < player.max_hp; i++)
        {
            Vector2 pos = new Vector2(left + (right - left) / player.max_hp * i, transform.position.y);
            icons.Add(Instantiate(icon_prefab, pos, Quaternion.identity, transform));
        }

        update_hp();
    }

    private void update_hp()
    {
        for (int i = 0; i < icons.Count; i++)
            icons[i].transform.Find("Fill").GetComponent<SpriteRenderer>().enabled = i < player.hp;
    }
}
