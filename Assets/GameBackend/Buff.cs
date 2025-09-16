using System.Collections.Generic;
using UnityEditor;
using GameBackend.Events;
using GameBackend.Status;

namespace GameBackend
{
    public class Buff : IBuffStatus, IEntityEventListener
    {
        protected Entity target;

        public virtual void buffStatus(PlayerStatus status)
        {
        }

        public virtual void eventActive<T>(T eventArgs) where T : EventArgs
        {
        }

        public virtual void update(float deltaTime, Entity entity)
        {
        }

        public virtual void registrarTarget(Entity target, object args=null)
        {
            if (this.target != null)
            {
                removeSelf();
            }
            
            this.target = target;
            target.addListener(this);
            target.addBuff(this);
        }

        public virtual void removeSelf()
        {
            target.removeListener(this);
            target.removeBuff(this);
        }

        public virtual bool active()
        {
            return true;
        }
    }
}