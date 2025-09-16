using GameFrontEnd.Objects;
using UnityEngine;

namespace GameBackend
{
    public abstract class Wand:MonoBehaviour, IEntityEventListener
    {
        protected PlayerObjectMagic player;
        public abstract float beforeDelay { get; }
        public abstract float afterDelay { get; }
        
        public abstract void normalAttack(Vector3 target);
        public abstract void eventActive<T>(T eventArgs) where T : EventArgs;

        public virtual void registrarTarget(Entity target, object args=null)
        {
            if (target is PlayerObjectMagic player)
            {
                this.player = player;
                player.addListener(this);
            }
        }

        public virtual void removeSelf()
        {
            player.removeListener(this);
        }
        public abstract void update(float deltaTime, Entity target);
    }
}