using UnityEngine;

namespace GameBackend.Events
{
    public class ElementHarmonyActive:EventArgs
    {
        public Entity player { get; }
        public Entity target { get; }
        public ElementHarmony element { get; }

        public ElementHarmonyActive(Entity player, Entity target, ElementHarmony element)
        {
            this.player = player;
            this.target = target;
            this.element = element;
        }
        
        public override void trigger()
        {
            Debug.Log(element.name);
            target.eventActive(this);
        }
    }
}