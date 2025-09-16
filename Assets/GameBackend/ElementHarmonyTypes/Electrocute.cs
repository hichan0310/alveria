using System.Collections.Generic;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class Electrocute:ElementHarmony
    {
        public override string name => "Electrocute";
        public GameObject effect;

        private Jungi buff = new Jungi();
        private List<AtkTags> lightning = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.lightningAttack };

        public static Electrocute instance;
        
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
            buff.registrarTarget(player);
            
            var stat = player.status;
            var dmg = stat.calculateTrueDamage(this.lightning, atkCoef: (float)(stat.elementMastery + 100) / 5);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, lightning).trigger();

            Destroy(Instantiate(effect, target.transform), 1); 
        }

        private class Jungi : BuffOnce
        {
            private List<AtkTags> water = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.waterAttack };
            private List<AtkTags> lightning = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.lightningAttack };


            public override void buffStatus(PlayerStatus status)
            {
                status.elementMastery += 20;
            }

            public override void eventActive<T>(T eventArgs)
            {
                if (eventArgs is DmgGiveEvent dmgEvent)
                {
                    if(dmgEvent.atkTags.Contains(AtkTags.elementharmony)) return;
                    if (dmgEvent.atkTags.Contains(AtkTags.waterAttack))
                    {
                        int dmg = dmgEvent.trueDmg/10;
                        var stat = dmgEvent.attacker.status;
                        dmg += stat.calculateTrueDamage(lightning, atkCoef: (float)(stat.elementMastery + 100) / 20);
                        new DmgGiveEvent(dmg, Vector3.back/8, dmgEvent.attacker, dmgEvent.target, lightning).trigger();
                    }
                    else if (dmgEvent.atkTags.Contains(AtkTags.lightningAttack))
                    {
                        int dmg = dmgEvent.trueDmg/10;
                        var stat = dmgEvent.attacker.status;
                        dmg += stat.calculateTrueDamage(water, atkCoef: (float)(stat.elementMastery + 100) / 20);
                        new DmgGiveEvent(dmg, Vector3.back/8, dmgEvent.attacker, dmgEvent.target, water).trigger();
                    }
                }
            }

            public override void registrarTarget(Entity target, object args = null)
            {
                base.registrarTarget(target, args);
                
                if (args is ITimeInfo t) this.targets[target] = t.time;
                else this.targets[target] = 6;
            }
        }
    }
}