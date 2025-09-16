using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.MoonSlash
{
    public class MoonHit:MonoBehaviour, IEntityEventListener
    {
        public void eventActive<T>(T eventArgs) where T : EventArgs
        {
            if (eventArgs is ElementHarmonyActive e)
            {
                
            }
        }

        public void registrarTarget(Entity target, object args = null)
        {
            throw new System.NotImplementedException();
        }

        public void removeSelf()
        {
            throw new System.NotImplementedException();
        }

        public void update(float deltaTime, Entity target)
        {
            throw new System.NotImplementedException();
        }
    }
}