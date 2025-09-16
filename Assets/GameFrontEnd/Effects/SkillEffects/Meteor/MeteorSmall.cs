using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

public class MeteorSmall : SkillEffect
{
    public GameObject hitEffect;
    
    public PlayerStatus stat { get; set; }
    
    private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.normalSkill };
    private float[] elementStack = new float[Tag.elementTypeCount];
    private Rigidbody2D rb;
    
    void Start()
    {
        timeIgnore = true;
        rb = GetComponent<Rigidbody2D>();
        elementStack[(int)ElementType.fire] = 0.2f;
    }


    protected override void update(float deltaTime)
    {
        
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        var hit=Instantiate(hitEffect);
        hit.transform.position = this.transform.position;
        List<Collider2D> a = getTouchedColliders(hit.GetComponent<Collider2D>());
        if (a != null)
        {
            foreach (var col in a)
            {
                if (col.gameObject.layer == 3) attack(col);
            }
        }
        Destroy(hit.gameObject, 2);
        Destroy(gameObject);
    }

    private void attack(Collider2D col)
    {
        var e = col.gameObject.GetComponent<Entity>();
        if (e == stat.entity) return;
        if (e)
        {
            var tag = atkTags.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: 100);
            new DmgGiveEvent(dmg, Vector3.zero, stat.entity, e, tag, elementStack).trigger();
        }
    }
}
