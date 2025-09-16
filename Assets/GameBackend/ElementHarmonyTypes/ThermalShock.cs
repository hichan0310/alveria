using System.Collections.Generic;
using GameBackend.Buffs;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class ThermalShock : ElementHarmony
    {
        public static ThermalShock instance;
        private DefDecreaseOnce debuff = new DefDecreaseOnce();
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.fireAttack };

        public GameObject effect;

        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }

        public override string name => "ThermalShock";

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            var coef = (100 + player.status.elementMastery);
            var dmg = player.status.calculateTrueDamage(atkTags, atkCoef: coef);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, atkTags).trigger();

            debuff.registrarTarget(target);
            Destroy(Instantiate(effect, target.transform), 1);
        }

        private class DefDecreaseOnce : BuffOnce
        {
            public override void buffStatus(PlayerStatus status)
            {
                status.increaseDef -= 30;
            }

            public override void eventActive<T>(T eventArgs)
            {
            }

            public override void registrarTarget(Entity target, object args = null)
            {
                base.registrarTarget(target);

                if (args is ITimeInfo t) this.targets[target] = t.time;
                else this.targets[target] = 8;
            }
        }
    }
}