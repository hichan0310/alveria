namespace GameBackend.Skills.SpecialSkill
{
    public class EmptySpecialSkill:SpecialSkill
    {
        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void update(float deltaTime, Entity entity)
        {
            
        }

        public override string skillName { get; }
        public override string description { get; }
        public override bool active { get; }
        public override float timeleft { get; set; }
        public override void execute()
        {
            
        }
    }
}