using GameBackend;
using GameBackend.Skills.NormalSkill;
using GameBackend.Status;

namespace GameFrontEnd.Effects.SkillEffects.FireWall
{
    public class FireWall:NormalSkill
    {
        public WallEffect effect;
        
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
            var e=Instantiate(effect);
            e.transform.position = AimSupport.Instance.target;
            e.player = player;
            e.stat = player.status;
        }
    }
}