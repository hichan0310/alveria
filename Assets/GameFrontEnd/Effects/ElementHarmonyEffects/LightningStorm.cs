using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class LightningStorm:SkillEffect
    {
        public DmgGiveEvent dmgGiveEvent{get;set;}
        
        private bool dmg1=false;
        private bool dmg2=false;
        
        private HashSet<Entity> entities1 = new HashSet<Entity>();
        private HashSet<Entity> entities2 = new HashSet<Entity>();
        
        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            dmg1 = false;
            dmg2 = false;
            if (timer is >= 0.2f and < 0.35f)
            {
                dmg1=true;
            }
            else if (timer is >= 0.8f and < 0.95f)
            {
                dmg2=true;
            }
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            var entity = other.gameObject.GetComponent<Entity>();
            if(entity==null) return;
            if (dmg1)
            {
                if(!entities1.Add(entity)) return;
                dmgGiveEvent.target=entity;
                dmgGiveEvent.trigger();
            }
            else if (dmg2)
            {
                if(!entities2.Add(entity)) return;
                dmgGiveEvent.target=entity;
                dmgGiveEvent.trigger();
            }
        }
    }
}