using System;
using System.Collections.Generic;
using GameBackend.Events;
using NUnit.Framework;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class AbyssBolt:ElementHarmony
    {
        public override string name => "AbyssBolt";
        public GameObject effect;
        public GameObject lightning;
        
        private InvokeManager manager=new InvokeManager();
        
        public static AbyssBolt instance;

        private List<AtkTags> lightningTags = new List<AtkTags>() { AtkTags.lightningAttack, AtkTags.elementharmony };
        private List<AtkTags> shadowTags = new List<AtkTags>() { AtkTags.shadowAttack, AtkTags.elementharmony };
        
        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }
        
        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            var stat = player.status;
            int dmg = stat.calculateTrueDamage(shadowTags, atkCoef: (float)(stat.elementMastery + 200) / 1.5f);
            new DmgGiveEvent(dmg, Vector3.up/2, player, target, shadowTags).trigger();
            new Corrosion(5).registrarTarget(player);
            
            Destroy(Instantiate(effect, target.transform).gameObject, 1);
            for (int i = 0; i < 5; i++)
            {
                manager.invoke(lightningEffect, new List<object> { player, target }, 0.2f*i);
            }
        }

        private void lightningEffect(List<object> args)
        {
            if (args[0] is Entity player && args[1] is Entity target)
            {
                var stat = player.status;
                int dmg = stat.calculateTrueDamage(lightningTags, atkCoef: (float)(stat.elementMastery + 200) / 4);
                new DmgGiveEvent(dmg, Vector3.zero, player, target, lightningTags).trigger();
                Destroy(Instantiate(lightning, target.transform).gameObject, 0.5f);
            }
        }

        private void Update()
        {
            manager.update(TimeManager.deltaTime);
        }
    }
}