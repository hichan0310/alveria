using System;
using System.Collections.Generic;
using GameBackend.Events;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class SuperConduct : ElementHarmony
    {
        public override string name => "SuperConduct";
        public GameObject effect;

        public static SuperConduct instance;

        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(this.gameObject);
        }

        private List<AtkTags> atkTags = new List<AtkTags>()
            { AtkTags.elementharmony, AtkTags.elementharmony, AtkTags.freezeDamage, AtkTags.lightningAttack };

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            Destroy(Instantiate(effect, target.transform), 1);

            var stat = player.status;
            var dmg = stat.calculateTrueDamage(atkTags, addDmg: stat.elementMastery + 100);
            var dmgEvent = new DmgGiveEvent(dmg, Vector3.zero, player, target, atkTags);

            if (Freeze.debuff != null)
            {
                var targetStack = Freeze.debuff.getTargetStack(target);
                takeEvent.realDmg = (int)((float)takeEvent.realDmg * ((float)targetStack / 1.5f + 1));
                dmgEvent.trueDmg = (int)((float)dmgEvent.trueDmg * ((float)targetStack / 3 + 1));
                giveEvent.force *= 2;
                Freeze.debuff.DecreaseTargetStack(target);
            }

            dmgEvent.trigger();
        }
    }
}