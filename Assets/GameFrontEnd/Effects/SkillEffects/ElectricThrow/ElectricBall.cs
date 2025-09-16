using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.ElectricThrow
{
    public class ElectricBall : SkillEffect
    {
        public ElectricCharged charged;
        public GameObject hitEffect;
        public Transform target { get; set; }
        public Vector2 direction { get; set; }
        public int charge { get; set; }
        public Entity player { get; set; }

        private List<AtkTags> lightningTags = new List<AtkTags>() { AtkTags.lightningAttack, AtkTags.normalSkill };

        private Rigidbody2D rb;

        public bool go { get; set; } = false;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }


        protected override void update(float deltaTime)
        {
            if (!go) return;
            
            timer += deltaTime;
            if (timer > 20) Destroy(gameObject);
            
            if (target)
            {
                direction = (target.position - this.transform.position).normalized;
            }

            this.rb.MovePosition(this.rb.position + direction * (20 * deltaTime));
        }

        protected override void OnTriggerEnter2D(Collider2D other)
        {
            if (!go) return;
            
            var hit = Instantiate(hitEffect);
            hit.transform.position = this.transform.position;
            var e = other.gameObject.GetComponent<Entity>();
            if (e != null)
            {
                var stat = player.status;
                if(charge==2) charge += 2;
                int dmg = stat.calculateTrueDamage(lightningTags, atkCoef: 100+charge*40);
                new DmgGiveEvent(dmg, Vector3.zero, player, e, lightningTags).trigger();

                var ch = Instantiate(charged, e.transform);
                ch.player = player;
                ch.registrarTarget(e);
            }
            Destroy(gameObject);
            Destroy(hit.gameObject, 1);
        }
    }
}