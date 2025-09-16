using System.Collections.Generic;

namespace GameBackend.Status
{
    public class Status
    {
        public Entity entity { get; set; }
        public static Status JustObjectStatus = new Status();

        public virtual bool dmgTake(int realDmg)
        {
            return false;
        }

        public virtual int calculateTrueDamage(List<AtkTags> atkTags, float atkCoef = 0, float hpCoef = 0,
            float defCoef = 0,
            int addDmg = 0)
        {
            return 0;
        }

        public virtual int calculateTakeDamage(int trueDamage, List<AtkTags> atkTags)
        {
            return 0;
        }

        public virtual void heal(int amount)
        {
            
        }
    }
}