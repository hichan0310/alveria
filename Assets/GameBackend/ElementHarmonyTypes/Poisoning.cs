using System.Collections.Generic;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class Poisoning:ElementHarmony
    {
        public override string name => "Poisoning";
        Poison poison = new Poison();
        public GameObject effect;

        public static Poisoning instance;
        
        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }
        
        private class PoisonDmg : IDamageInfo, IEntityInfo
        {
            Entity attacker;

            public PoisonDmg(Entity entity)
            {
                attacker = entity;
            }

            public int damage
            {
                get
                {
                    var stat = attacker.status;
                    return (int)((float)stat.elementMastery/2f) + 10;
                }
            }

            public Entity entity => attacker;
        }
        
        List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.shadowAttack };
        
        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            var stat = player.status;
            var dmg=stat.calculateTrueDamage(atkTags, atkCoef:20);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, atkTags).trigger();
            new Corrosion(5).registrarTarget(player);
            
            Destroy(Instantiate(effect, target.transform), 1);
            poison.registrarTarget(target, new PoisonDmg(player));
        }

        private class Poison : BuffOnce
        {
            private class DmgTimer
            {
                public float timer;
                public int trueDmg;
                public Entity entity;

                public DmgTimer(float timer, int trueDmg, Entity entity)
                {
                    this.timer = timer;
                    this.trueDmg = trueDmg;
                    this.entity = entity;
                }
            }
            
            private Dictionary<Entity, DmgTimer> dmgTimers = new Dictionary<Entity, DmgTimer>();

            public override void registrarTarget(Entity target, object args = null)
            {
                base.registrarTarget(target, args);
                
                if (args is ITimeInfo t) this.targets[target] = t.time;
                else this.targets[target] = 10;
                
                if(args is IDamageInfo d) dmgTimers[target] = new DmgTimer(0, d.damage, null);
                else dmgTimers[target] = new DmgTimer(0, 100, null);
                
                if(args is IEntityInfo e) dmgTimers[target].entity = e.entity;
            }

            public override void buffStatus(PlayerStatus status)
            {
                
            }

            public override void eventActive<T>(T eventArgs)
            {
                
            }

            public override void update(float deltaTime, Entity entity)
            {
                base.update(deltaTime, entity);
                
                var dmg = dmgTimers[entity];
                dmg.timer += deltaTime;

                while (dmg.timer > 0.3)
                {
                    dmg.timer -= 0.3f;
                    new DmgGiveEvent(dmg.trueDmg, Vector3.zero, dmg.entity, entity, new List<AtkTags>()
                        {
                            AtkTags.elementharmony, AtkTags.poisonDamage
                        }).trigger();
                }
            }
        }
    }
}