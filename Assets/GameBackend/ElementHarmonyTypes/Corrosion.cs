using System.Collections.Generic;
using GameBackend.Events;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class Corrosion : Buff
    {
        private float timer = 0;
        private int times { get; set; }

        public Corrosion(int times)
        {
            this.times = times;
        }

        public override void update(float deltaTime, Entity entity)
        {
            timer += deltaTime;
            if (timer >= 1.5f)
            {
                timer -= 1.5f;
                times -= 1;

                List<AtkTags> atkTags = new List<AtkTags>();
                atkTags.Add(AtkTags.bloodLossDamage);
                atkTags.Add(AtkTags.selfHit);
                var stat = target.status;
                if((float)stat.nowHp<(float)stat.maxHp*0.2f) return;
                var tmp = (int)((float)stat.nowHp * 0.1f);
                if (tmp > 100) tmp = 100;
                new DmgGiveEvent(tmp, Vector3.zero, target, target, atkTags).trigger();

                if (times <= 0)
                {
                    removeSelf();
                }
            }
        }
    }
}