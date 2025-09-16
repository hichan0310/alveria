using GameBackend.Events;
using GameBackend.Status;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class ScaldingZone:ElementHarmony
    {
        public override string name => "ScaldingZone";
        // fire+water
        // 증기 필드를 형성하여 지속 피해, 방어력 감소
        
        public static ScaldingZone instance;
        private DefDecreaseOnce debuff = new DefDecreaseOnce();
        
        public GameObject effect;
        public Steem steem;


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
            debuff.registrarTarget(target);
            var tt = Instantiate(effect);
            tt.transform.position = target.transform.position;
            Destroy(tt, 1);
            var t=Instantiate(steem);
            t.transform.position=target.transform.position;
            t.attacker=player;
        }
        
        private class DefDecreaseOnce : BuffOnce
        {
            public override void buffStatus(PlayerStatus status)
            {
                status.increaseDef -= 10;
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