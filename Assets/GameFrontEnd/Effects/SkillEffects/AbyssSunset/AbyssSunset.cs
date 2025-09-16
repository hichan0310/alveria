using GameBackend;
using GameBackend.Skills.NormalSkill;
using GameBackend.Status;

namespace GameFrontEnd.Effects.SkillEffects.AbyssSunset
{
    public class AbyssSunset:NormalSkill
    {
        public SunLight sunlight;
        private ElementMasteryIncrease buff = new();
        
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
            Instantiate(sunlight).stat=player.status;
            buff.registrarTarget(player);
        }

        private class ElementMasteryIncrease : BuffOnce
        {
            public override void buffStatus(PlayerStatus status)
            {
                status.elementMastery += 200;
            }

            public override void eventActive<T>(T eventArgs)
            {
                
            }

            public override void registrarTarget(Entity target, object args = null)
            {
                base.registrarTarget(target, args);
                
                if (args is ITimeInfo t) this.targets[target] = t.time;
                else this.targets[target] = 15;
            }
        }
        
    }
}