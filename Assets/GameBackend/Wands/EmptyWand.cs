using UnityEngine;

namespace GameBackend.Wands
{
    public class EmptyWand:Wand
    {
        public override float beforeDelay => 0; 
        public override float afterDelay => 0;

        public override void normalAttack(Vector3 target)
        {
            
        }

        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void update(float deltaTime, Entity target)
        {
            
        }
    }
}