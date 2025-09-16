using GameBackend;
using GameBackend.Skills.NormalSkill;

namespace GameFrontEnd.Effects.SkillEffects.MoonSlash
{
    public class MoonSlash:NormalSkill
    {
        public Moon effect;
        
        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void update(float deltaTime, Entity entity)
        {
            
        }

        public override string skillName => "달의 참격";

        public override string description =>
            "달을 소환하여 4초동안 존재하면서 주변에 지속적으로 빙결 반응을 일으키는 얼음 원소 피해를 입힌다. 이후 잠시 시간을 느리게 하여 여러 번의 일반 공격으로 적용되는 참격이 나오고 마지막에 매우 강한 참격을 날린다. 마지막 공격의 치명타 확률은 50% 증가된다. ";

        public override bool active => true;
        public override float timeleft { get; set; }
        public override void execute()
        {
            var eff = Instantiate(effect);
            eff.player = this.player;
            eff.transform.position = AimSupport.Instance.target;
        }
    }
}