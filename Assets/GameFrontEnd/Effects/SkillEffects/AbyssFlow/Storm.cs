using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class Storm : SkillEffect
    {
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.windAttack, AtkTags.normalSkill };
        public PlayerStatus stat { get; set; }
        private List<GameObject> hitObjects = new List<GameObject>();
        private float[] element=new float[Tag.elementTypeCount];
        private int count = 0;
        private ParticleSystem particle;
        private Collider2D collider;

        private void Start()
        {
            collider = gameObject.GetComponent<Collider2D>();
            particle = GetComponent<ParticleSystem>();
            element[(int)ElementType.wind] = 0.2f;
            transform.GetChild(0).gameObject.GetComponent<PullingMobs>().entity = stat.entity;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (count < 20)
            {
                if (timer > 0.3f)
                {
                    count++;
                    timer -= 0.3f;
                    collider.enabled = true;
                }
                else if (timer > 0.1f)
                {
                    collider.enabled = false;
                    hitObjects = new List<GameObject>();
                }
            }
            else
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                if(timer>1) Destroy(gameObject);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (hitObjects.Contains(other.gameObject)) return;
            hitObjects.Add(other.gameObject);
            var e = other.gameObject.GetComponent<Entity>();
            if (e == null) return;
            if (e == stat.entity) return;

            var tag = atkTags.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: 20 + (float)stat.elementMastery / 20);
            float force = (this.transform.position.x > other.transform.position.x) ? 0.3f : -0.3f;
            new DmgGiveEvent(dmg, force*Vector3.right, stat.entity, e, atkTags, element).trigger();
        }
    }
}