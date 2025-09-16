namespace GameBackend.Events
{
    public class JustDodgeEvent:EventArgs
    {
        public Entity entity { get; }

        public JustDodgeEvent(Entity entity)
        {
            this.entity = entity;
        }
        
        public override void trigger()
        {
            entity.eventActive(this);
        }
    }
}