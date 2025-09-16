using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd
{
    public class OnlyOneHitEntity:SkillEffect
    {
        public DmgGiveEvent dmgGiveEvent{get;set;}
        private Collider2D col2D;
        private bool check;
        public float hitTime { get; set; } = 0.1f;
        
        private HashSet<Entity> entities=new HashSet<Entity>();

        private void Start()
        {
            col2D = GetComponent<Collider2D>();
        }


        private void OnCollisionStay2D(Collision2D other)
        {
            Entity e=other.gameObject.GetComponent<Entity>();
            if (e != null)
            {
                if(entities.Contains(e)) return;
                dmgGiveEvent.target = e;
                dmgGiveEvent.trigger();
                entities.Add(e);
            }
        }

        protected override void update(float deltaTime)
        {
            if (timer >= hitTime)
            {
                col2D.enabled=false;
                return;
            }
            timer+=deltaTime;
        }
    }
}