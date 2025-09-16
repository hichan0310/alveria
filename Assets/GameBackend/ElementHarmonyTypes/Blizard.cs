using System;
using System.Collections.Generic;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class Blizard:ElementHarmony
    {
        public override string name => "Blizard";
        public BlizardObject blizard;
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.iceAttack, AtkTags.freezeDamage };
        
        public static Blizard instance;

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
            var b = Instantiate(blizard);
            b.transform.position=target.gameObject.transform.position;
            
            var stat = player.status;
            var dmg=stat.calculateTrueDamage(atkTags, atkCoef:20f+(float)stat.elementMastery/2);
            b.dmgGiveEvent=new DmgGiveEvent(dmg, Vector3.zero, player, target, atkTags);
            b.center = new Vector3(b.transform.position.x, b.transform.position.y, 1);
        }
    }
}