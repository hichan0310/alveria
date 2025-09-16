using System.Collections.Generic;
using System.Linq;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class Freeze : ElementHarmony
    {
        public override string name => "Freeze";
        public static Freeze instance;
        public GameObject effect;

        public static DefDecreaseStack debuff { get; private set; } 

        private readonly List<AtkTags> tags = new List<AtkTags>()
            { AtkTags.elementharmony, AtkTags.freezeDamage, AtkTags.iceAttack };

        private float[] element = new float[Tag.elementTypeCount];

        private void Start()
        {
            if (instance == null)
            {
                instance = this;
                debuff = new DefDecreaseStack();
            }
            else
            {
                Destroy(gameObject);
            }

            element[(int)ElementType.ice] = 0.5f;
        }

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            debuff.registrarTarget(target);
            Destroy(Instantiate(effect, target.transform).gameObject, 1);

            var stat = player.status;
            var tag=tags.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: (float)stat.elementMastery/2 + 100);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, tag, element).trigger();
            takeEvent.realDmg=(int)(1.5f*takeEvent.realDmg);
        }

        public class DefDecreaseStack : BuffStackLimited
        {
            private readonly List<AtkTags> tags = new List<AtkTags>()
                { AtkTags.elementharmony, AtkTags.freezeDamage, AtkTags.iceAttack };

            protected override float defaultTime => 6;
            protected override int limitStack => 3;

            public int getTargetStack(Entity target)
            {
                if(targets.ContainsKey(target)) return this.targets[target].stack;
                else return 0;
            }

            public void DecreaseTargetStack(Entity target, int amount = 1)
            {
                if(!targets.ContainsKey(target)) return;
                if (targets[target].stack >= 1)
                {
                    targets[target].stack-=1;
                    targets[target].time=this.defaultTime;
                }
                else
                {
                    removeTarget(target);
                }
            }

            public override void buffStatus(PlayerStatus status)
            {
                status.increaseAtk -= 10;
                status.increaseDef -= 20 * targets[status.entity].stack;
            }
            
            public override void registrarTarget(Entity target, object args = null)
            {
                if (!targets.ContainsKey(target)) target.speed *= 0.5f;

                base.registrarTarget(target, args);
            }

            public override void eventActive<T>(T eventArgs)
            {
                if (eventArgs is DmgTakeEvent d)
                {
                    if (d.atkTags.Contains(AtkTags.elementharmony) && !d.atkTags.Contains(AtkTags.poisonDamage) && !d.atkTags.Contains(AtkTags.freezeDamage))
                    {
                        
                        var stat = d.attacker.status;
                        int c = targets[d.target].stack;
                        float coef = c;
                        if (limitStack == c) coef *= 3f;
                        var tag=tags.ToList();
                        var dmg = stat.calculateTrueDamage(tag, atkCoef: coef * (stat.elementMastery + 200) / 2);
                        
                        new DmgGiveEvent(dmg, Vector3.back, d.attacker, d.target, tag).trigger();
                        removeTarget(d.target);
                    }
                }
            }
            
            protected override void removeTarget(Entity target)
            {
                target.speed /= 0.5f;
                base.removeTarget(target);
            }
        }
    }
}