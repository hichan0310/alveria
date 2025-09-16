using System;
using GameBackend.Status;

namespace GameBackend.ElementHarmonyTypes.TestMagicBullet
{
    public class TestPlayerData:Entity
    {
        public static TestPlayerData instance;
        
        public int atk;
        public int def;
        public int hp;
        public float crit;
        public float critDmg;
        public int elementMastery;

        private void Start()
        {
            this.statusData = new PlayerStatus(hp, atk, def);
            if (statusData is PlayerStatus data)
            {
                data.elementMastery = elementMastery;
                data.crit = crit;
                data.critDmg = critDmg;
            }

            if (instance == null) instance = this;
            else Destroy(this.gameObject);
            
            base.Start();
        }
    }
}