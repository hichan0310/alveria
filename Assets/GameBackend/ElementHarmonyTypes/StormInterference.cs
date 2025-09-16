using System;
using System.Collections.Generic;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class StormInterference:ElementHarmony
    {
        public override string name => "StormInterference";
        public LightningStorm effect;
        
        public static StormInterference instance;

        private List<AtkTags> atkTags = new List<AtkTags>()
        {
            AtkTags.lightningAttack, AtkTags.elementharmony
        };
        
        private void Start()
        {
            if(instance==null)
                instance = this;
            else
                Destroy(this);
        }

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            var storm = Instantiate(effect);
            Destroy(storm.gameObject, 1f);
            storm.transform.position = target.transform.position;

            var stat = player.status;
            var dmg = stat.calculateTrueDamage(atkTags, atkCoef: (float)stat.elementMastery / 1.5f + 70);
            storm.dmgGiveEvent = new DmgGiveEvent(dmg, Vector3.back, player, target, atkTags);
        }
    }
}