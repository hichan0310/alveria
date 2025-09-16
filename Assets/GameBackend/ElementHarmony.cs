using GameBackend.Events;
using UnityEngine;

namespace GameBackend
{
    public abstract class ElementHarmony:MonoBehaviour
    {
        public abstract string name { get; }
        public virtual void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            new ElementHarmonyActive(player, target, this).trigger();
        }
    }
}