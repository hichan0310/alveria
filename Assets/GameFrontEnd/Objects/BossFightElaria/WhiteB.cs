using System;
using GameBackend;
using UnityEngine;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class WhiteB:SkillEffect
    {
        public Elaria elaria{get;set;}
        
        private float speed = 40;
        public float angle {get; set; }
        public float homingAngle { get; set; }=Mathf.PI*4;
        private Rigidbody2D rb;
        
        private Vector2 direction;

        private void Start()
        {
            this.rb = this.GetComponent<Rigidbody2D>();
            this.direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (timer > 0.3)
            {
                this.direction = (elaria.transform.position-this.transform.position).normalized;
            }
            this.rb.MovePosition(this.rb.position + direction * (this.speed * deltaTime));
        }
        
        protected void OnCollisionEnter2D (Collision2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                return;
            }
            Elaria e = other.gameObject.GetComponent<Elaria>();
            if(e!=null) e.shieldDmg(10);
            
            destroy();
        }
    }
}