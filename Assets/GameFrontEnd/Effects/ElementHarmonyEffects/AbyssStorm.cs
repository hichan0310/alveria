using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class AbyssStorm:SkillEffect
    {
        private bool tmp=true;
        private List<Entity> entities = new List<Entity>();
        public PlayerStatus stat{get;set;}
        public DmgGiveEvent dmgGiveEvent { get; set; }
        
        private List<AtkTags> fireTags = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.elementharmony };
        private float[] fireElements = new float[Tag.elementTypeCount];
        
        private List<AtkTags> iceTags = new List<AtkTags>() { AtkTags.iceAttack, AtkTags.elementharmony };
        private float[] iceElements = new float[Tag.elementTypeCount];
        
        private List<AtkTags> waterTags = new List<AtkTags>() { AtkTags.waterAttack, AtkTags.elementharmony };
        private float[] waterElements = new float[Tag.elementTypeCount];
        
        private List<AtkTags> lightningTags = new List<AtkTags>() { AtkTags.lightningAttack, AtkTags.elementharmony };
        private float[] lightningElements = new float[Tag.elementTypeCount];

        private void Start()
        {
            fireElements[(int)ElementType.fire] = 0.35f;
            iceElements[(int)ElementType.ice] = 0.35f;
            waterElements[(int)ElementType.water] = 0.35f;
            lightningElements[(int)ElementType.lightning] = 0.35f;
        }


        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (timer >= 0.1f)
            {
                tmp=false;
            }
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if(!tmp) return;
            var e = other.gameObject.GetComponent<Entity>();
            if(e==null) return;
            if(entities.Contains(e)) return;
            entities.Add(e);
            dmgGiveEvent.target = e;

            dmgGiveEvent.trueDmg=stat.calculateTrueDamage(fireTags, addDmg: (int)(stat.elementMastery*1.5f)+50);
            dmgGiveEvent.atkTags = fireTags;
            dmgGiveEvent.elementsStack = fireElements;
            dmgGiveEvent.trigger();
            
            dmgGiveEvent.trueDmg=stat.calculateTrueDamage(iceTags, addDmg: (int)(stat.elementMastery*1.5f)+50);
            dmgGiveEvent.atkTags = iceTags;
            dmgGiveEvent.elementsStack = iceElements;
            dmgGiveEvent.trigger();
            
            dmgGiveEvent.trueDmg=stat.calculateTrueDamage(waterTags, addDmg: (int)(stat.elementMastery*1.5f)+50);
            dmgGiveEvent.atkTags = waterTags;
            dmgGiveEvent.elementsStack = waterElements;
            dmgGiveEvent.trigger();
            
            dmgGiveEvent.trueDmg=stat.calculateTrueDamage(lightningTags, addDmg: (int)(stat.elementMastery*1.5f)+50);
            dmgGiveEvent.atkTags = lightningTags;
            dmgGiveEvent.elementsStack = lightningElements;
            dmgGiveEvent.trigger();
        }
    }
}