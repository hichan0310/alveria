using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class Boom:SkillEffect
    {
        public PlayerStatus stat { get; set; }
        private List<GameObject> hitObjects = new List<GameObject>();
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.windAttack, AtkTags.normalSkill };
        private float[] element=new float[Tag.elementTypeCount];
        private Collider2D col;
        private int count = 0;
        
        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (count == 0 && timer >= 0.1f)
            {
                count++;
                col.enabled = false;
            }
            else if (timer >= 1)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            col = GetComponent<Collider2D>();
            element[(int)ElementType.wind] = 1;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (hitObjects.Contains(other.gameObject)) return;
            hitObjects.Add(other.gameObject);
            var e = other.gameObject.GetComponent<Entity>();
            if (e == null) return;
            if (e == stat.entity) return;

            var tag = atkTags.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: 200);
            new DmgGiveEvent(dmg, Vector3.up*2, stat.entity, e, atkTags, element).trigger();
        }
    }
}