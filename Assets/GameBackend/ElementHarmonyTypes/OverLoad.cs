using System;
using GameBackend.Events;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class OverLoad:ElementHarmony
    {
        public override string name => "OverLoad";
        public GameObject effect;
        
        public static OverLoad instance;

        private void Start()
        {
            if(instance == null)
                instance = this;
            else
                Destroy(this);
        }

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            Destroy(Instantiate(effect, target.transform), 1);
            takeEvent.realDmg = (int)((float)takeEvent.realDmg * 2 * ((float)player.status.elementMastery/150+1));
            giveEvent.force *= 4;
        }
    }
}