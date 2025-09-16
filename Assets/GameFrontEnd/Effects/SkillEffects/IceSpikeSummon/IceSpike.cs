using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Effects.SkillEffects.IceSpikeSummon
{
    public class IceSpike : SkillEffect
    {
        public int number { get; set; }
        public bool active { get; set; } = false;
        public Entity player { get; set; }
        public GameObject target { get; set; } = null;

        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.iceAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];


        public float angle { get; set; }

        private Rigidbody2D rb;
        public GameObject hitEffect;


        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            elementStack[(int)ElementType.ice] = 0.1f;
        }

        protected override void update(float deltaTime)
        {
            if (!active)
            {
                timer += deltaTime;
                if (timer < 0.4f)
                {
                    angle += deltaTime * (0.7f - timer) / 0.49f * 1000 * (2 + Random.value);
                    rb.rotation = angle;
                }
                else if (timer < 0.7f)
                {
                    angle += deltaTime * (0.7f - timer) / 0.49f * 360 * (2 + Random.value);
                    rb.rotation = angle;
                }
                else
                {
                    Destroy(transform.Find("tmptail").gameObject);
                    active = true;
                    timer = 0;
                }
            }
            else if (target)
            {
                Vector2 dir = target.transform.position - this.transform.position;
                rb.rotation = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                dir.Normalize();
                rb.linearVelocity = dir * 10;
            }
        }

        protected override void OnTriggerEnter2D(Collider2D other)
        {
            var hit = Instantiate(hitEffect);
            hit.transform.position = this.transform.position;
            foreach (var col in getTouchedColliders(hit.GetComponent<Collider2D>()))
            {
                attack(col);
            }

            Destroy(hit.gameObject, 2);
            Destroy(gameObject);
        }

        private void attack(Collider2D col)
        {
            var e = col.gameObject.GetComponent<Entity>();
            if (e == player) return;
            if (e)
            {
                var tag = atkTags.ToList();
                var dmg = player.status.calculateTrueDamage(tag, atkCoef: 33);
                new DmgGiveEvent(dmg, Vector3.zero, player, e, tag, elementStack).trigger();
            }
        }
    }
}