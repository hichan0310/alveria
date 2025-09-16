namespace GameBackend.Events
{
    public class HealEvent:EventArgs
    {
        private Entity entity;
        private int amount;

        public HealEvent(Entity entity, int amount)
        {
            this.entity = entity;
            this.amount = amount;
        }


        public override void trigger()
        {
            entity.status.heal(amount);
            entity.eventActive(this);
        }
    }
}