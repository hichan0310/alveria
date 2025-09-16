using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using GAP_ParticleSystemController;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class AbyssBullet : SkillEffect
    {
        public PlayerStatus stat { get; set; }
        private Collider2D col;
        private Rigidbody2D rb;
        public GameObject HitEffect;
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.shadowAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        private float time;

        private void Start()
        {
            col = GetComponent<Collider2D>();
            rb = GetComponent<Rigidbody2D>();
            var angle = Random.value * Mathf.PI * 0.3f + Mathf.PI * 0.35f;
            rb.linearVelocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 6;
            elementStack[(int)ElementType.shadow] = 0.2f;
            time = Random.value * 0.3f + 0.5f;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (timer >= time)
            {
                var tmp = Instantiate(HitEffect);
                tmp.transform.position = transform.position;
                var collider2d = tmp.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(collider2d))
                {
                    attack(col);
                }
                destroy();
                Destroy(tmp.gameObject, 1);
            }
        }

        private void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (!target) return;
            if (target == stat.entity) return;
            if (target)
            {
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 30);
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, stat.entity, target, tag, elementStack).trigger();
            }
        }
    }
}