using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameFrontEnd.Effects;
using UnityEngine;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class RedBall:SkillEffect
    {
        public Ball ball{get;set;}
        public Elaria elaria{get;set;}
        
        public float speed;

        private Vector3 direction;

        private void Start()
        {
            AimSupport.Instance.moreLockOn.Add(this.gameObject);
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (timer >= 20f)
            {
                destroy();
            }
            if (ball)
            {
                direction = (ball.transform.position-this.transform.position).normalized;
            }
            
            Vector3 movement = direction * (speed * deltaTime);
            this.transform.position += movement;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("PlayerMagic"))
            {
                destroy();
            }
            else if (other.gameObject.CompareTag("Player"))
            {
                List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.shadowAttack, AtkTags.notcriticalHit };
                var dmg = elaria.status.calculateTrueDamage(atkTags, atkCoef: 10);

                Entity e=other.gameObject.GetComponent<Entity>();

                new DmgGiveEvent(dmg, Vector3.zero, elaria, e, atkTags).trigger();
                destroy();
            }
            else if (other.gameObject.name == "ball_Ria(Clone)")
            {
                destroy();
            }
        }
    }
}