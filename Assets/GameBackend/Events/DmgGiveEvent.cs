using System.Collections.Generic;
using UnityEngine;

namespace GameBackend.Events
{
    public class DmgGiveEvent:EventArgs
    {
        public int trueDmg { get; set; }
        public Entity attacker { get; }
        public Entity target { get; set; }
        public Vector3 force { get; set; }
        public List<AtkTags> atkTags { get; set; }
        public float[] elementsStack { get; set; }
        

        public DmgGiveEvent(int trueDmg, Vector3 force, Entity attacker, Entity target, List<AtkTags> atkTags, float[] elementsStack=null)
        {
            name="DmgGiveEvent";
            this.trueDmg = trueDmg;
            this.force = force;
            this.attacker = attacker;
            this.target = target;
            this.atkTags = atkTags;
            this.elementsStack = elementsStack;
            if (elementsStack == null)
            {
                this.elementsStack = new float[Tag.elementTypeCount];
            }
        }

        public override void trigger()
        {
            //Debug.Log(target);
            if (attacker)
                attacker.eventActive(this);
            if (target)
                target.dmgtake(this);
        }
    }
}