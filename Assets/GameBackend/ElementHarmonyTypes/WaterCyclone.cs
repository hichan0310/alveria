using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;

namespace GameBackend.ElementHarmonyTypes
{
    public class WaterCyclone:ElementHarmony
    {
        public static WaterCyclone instance;
        
        public Cyclone cyclone;

        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }

        public override string name => "WaterCyclone";

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            Instantiate(cyclone, target.transform).attacker=player;
        }
    }
}