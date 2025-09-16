using System;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class AbyssSpreading:ElementHarmony
    {
        public override string name => "AbyssSpreading";
        public static AbyssSpreading instance;
        public AbyssStorm storm;
        

        private void Start()
        {
            if(instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            new Corrosion(5).registrarTarget(player);
            var s = Instantiate(storm);
            Destroy(s.gameObject, 1);
            s.transform.position = target.transform.position;

            s.stat = player.status;
            s.dmgGiveEvent = new DmgGiveEvent(0, Vector3.zero, player, null, null);
        }
    }
}