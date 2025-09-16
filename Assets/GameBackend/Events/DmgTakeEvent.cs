using System;
using System.Collections.Generic;
using GameBackend.Status;
using UnityEngine;

namespace GameBackend.Events
{
    public class DmgTakeEvent : EventArgs
    {
        public int realDmg { get; set; }
        public Entity attacker { get; }
        public Entity target { get; }
        public List<AtkTags> atkTags { get; }


        public DmgTakeEvent(int realDmg, Entity attacker, Entity target, List<AtkTags> atkTags)
        {
            name = "DmgTakeEvent";
            this.realDmg = realDmg;
            this.attacker = attacker;
            this.target = target;
            this.atkTags = atkTags;
        }

        public override void trigger()
        {
            if (atkTags.Contains(AtkTags.notTakeEvent)) return;
            DmgEventManager.Instance.TriggerDmgTakeEvent(this);
            target.eventActive(this);
            if (target.statusData is PlayerStatus data)
                if (data.nowHp <= 0)
                {
                    new EntityDieEvent(target, attacker).trigger();
                }
        }
    }
}