using System;
using System.Collections.Generic;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using NUnit.Framework;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class FrostShade:ElementHarmony
    {
        public override string name => "FrostShade";
        public FrostShadeProjectile projectile;
        
        public static FrostShade instance;
        public GameObject effect;
        private List<AtkTags> shadowTag=new List<AtkTags>() { AtkTags.elementharmony, AtkTags.shadowAttack, AtkTags.freezeDamage };
        private List<AtkTags> iceTag=new List<AtkTags>() { AtkTags.elementharmony, AtkTags.iceAttack, AtkTags.freezeDamage };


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
            var dmg = stat.calculateTrueDamage(shadowTag, atkCoef: (float)stat.elementMastery / 3 + 100);
            Destroy(Instantiate(effect, target.transform), 1);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, shadowTag).trigger();
            new Corrosion(5).registrarTarget(player);
            
            dmg = stat.calculateTrueDamage(shadowTag, atkCoef: (float)stat.elementMastery / 2 + 100);
            var d=new DmgGiveEvent(dmg, Vector3.zero, player, target, iceTag);
            for (int i = 0; i < 6; i++)
            {
                var tmp=Instantiate(projectile);
                tmp.angle = Mathf.PI / 3 * i;
                tmp.target = target;
                tmp.GetComponent<ProjectileMove>().dmgGiveEvent = d;
                // tmp.gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            }
        }
    }
}