using System.Collections.Generic;
using GameBackend.Status;
using Unity.Collections;
using UnityEngine;

namespace GameBackend
{
    public abstract class BuffOnce : IBuffStatus, IEntityEventListener
    {
        
        protected Dictionary<Entity, float> targets = new();

        public abstract void buffStatus(PlayerStatus status);

        public abstract void eventActive<T>(T eventArgs) where T : EventArgs;

        public virtual void registrarTarget(Entity target, object args=null)
        {
            if(targets.ContainsKey(target)) return;
            
            this.targets[target] = -1;
            target.addListener(this);
            target.addBuff(this);
        }

        public void removeSelf()
        {
            foreach (var target in targets)
            {
                target.Key.removeListener(this);
                target.Key.removeBuff(this);
            }
            targets.Clear();
        }

        protected virtual void removeTarget(Entity target)
        {
            target.removeListener(this);
            target.removeBuff(this);
            this.targets.Remove(target);
        }

        public virtual void update(float deltaTime, Entity entity)
        {
            if (!this.targets.ContainsKey(entity)) return;
            if(targets[entity] <= -0.5f) return;
            targets[entity] -= deltaTime;
            if (targets[entity] <= 0) removeTarget(entity);
        }
    }
}