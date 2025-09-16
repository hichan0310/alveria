using GameBackend.Status;

namespace GameBackend
{
    public class Summon:Entity
    {
        public Entity parent;
        public float lifeTime;
        
        public override PlayerStatus status
        {
            get => parent.status;
        }

        protected override void Awake()
        {
            base.Awake();
            statusData = null;
        }

        protected override void update(float deltaTime)
        {
            base.update(deltaTime);
            lifeTime -= deltaTime;
            if(lifeTime < 0) destroy();
        }
    }
}