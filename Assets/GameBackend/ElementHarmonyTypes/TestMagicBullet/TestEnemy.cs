using System;
using GameBackend.Events;
using GameBackend.Status;

namespace GameBackend.ElementHarmonyTypes.TestMagicBullet
{
    public class TestEnemy:Entity
    {
        protected override void Start()
        {
            this.statusData = new PlayerStatus(100000, 0, 100);
            base.Start();
        }

        public override bool dmgtake(DmgGiveEvent dmg)
        {
            var result = base.dmgtake(dmg);
            if(statusData is PlayerStatus data) data.nowHp = data.maxHp;
            return result;
        }
    }
}