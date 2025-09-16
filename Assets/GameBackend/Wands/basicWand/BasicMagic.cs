using System;
using GameBackend.Events;
using UnityEngine;

namespace GameBackend.Wands.basicWand
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BasicMagic:SkillEffect
    {
        Rigidbody2D rb;
        public DmgGiveEvent dmgInfo;

        public Vector3 targetPos
        {
            set
            {
                this.direction=(value - this.transform.position);
                direction.Normalize();
            }
        }

        public BasicMagicHitEffect hitEffect;
        private float speed=0;
        private float maxSpeed=20;
        private Vector3 direction;
        
        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            speed = Mathf.Min(maxSpeed, speed + deltaTime * 50);
            rb.linearVelocity = direction * speed;
            if(this.timer>0.7f) finish();
        }

        private void finish()
        {
            hitEffect = Instantiate(hitEffect);
            hitEffect.transform.position = this.transform.position;
            dmgInfo.force = this.direction * 0.6f;
            hitEffect.info = dmgInfo;
            Destroy(gameObject);
        }

        protected void OnCollisionEnter2D(Collision2D other)
        {
            finish();
        }
    }
}



