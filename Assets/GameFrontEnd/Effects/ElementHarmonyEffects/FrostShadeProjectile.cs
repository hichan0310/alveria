using System;
using GameBackend;
using Unity.VisualScripting;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class FrostShadeProjectile:SkillEffect
    {
        private Rigidbody2D rb;
        public float angle { get; set; }
        private Vector2 direction;
        private ProjectileMove projectileMove;
        public Entity target{get;set;}

        private void Start()
        {
            this.rb = this.GetComponent<Rigidbody2D>();
            this.direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            this.projectileMove = this.GetComponent<ProjectileMove>();
            projectileMove.targetEnemy = target.gameObject;
            rb.position=target.transform.position;
            rb.linearVelocity = direction * 3;
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;

            if (timer >= 0.3f)
            {
                projectileMove.finish();
            }
        }
    }
}