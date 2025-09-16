using System;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;

namespace GameBackend.ElementHarmonyTypes
{
    public class BlazingCyclone:ElementHarmony
    {
        public override string name => "BlazingCyclone";
        // fire+wind
        // 불 에너지를 모아서 주변 적에게 랜덤하게 불 투사체 발사
        
        public static BlazingCyclone instance;
        
        public Cyclone cyclone;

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
            Instantiate(cyclone, target.transform).attacker=player;
        }
    }
}