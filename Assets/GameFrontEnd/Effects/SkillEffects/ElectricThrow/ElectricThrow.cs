using GameBackend;
using GameBackend.Skills.NormalSkill;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.ElectricThrow
{
    class JustSkillBuff : BuffOnce
    {
        public override void registrarTarget(Entity target, object args = null)
        {
            base.registrarTarget(target, args);
            this.targets[target] = 10;
        }

        public override void buffStatus(PlayerStatus status)
        {
            status.dmgUp[(int)AtkTags.lightningAttack] += 20;
        }

        public override void eventActive<T>(T eventArgs)
        {
        }
    }
    
    public class ElectricThrow : NormalSkill
    {
        private JustSkillBuff buff = new JustSkillBuff();
        
        private float timer = 0;
        private bool executing = false;
        private int charge = 0;
        private int exed = 0;

        public GameObject chargeEffect;
        public ElectricBall electricBall;
        private ElectricBall ball;

        private float[] endTimer = new float[3] { 1f, 1.5f, 3f };
        private float[] exeTimer = new float[3] { 0.5f, 1f, 2f };
        private float[] sunInput = new float[2] { 0.3f, 0.3f };

        public override void eventActive<T>(T eventArgs)
        {
        }

        public override void update(float deltaTime, Entity entity)
        {
            if (this.executing)
            {
                ball.transform.position = player.transform.position + new Vector3(0, 1, 0);
                timer += deltaTime;
            }
            if (timer > endTimer[charge])
            {
                ball.direction = (AimSupport.Instance.target-ball.transform.position).normalized;
                ball.target = AimSupport.Instance.targetTransform;
                ball.charge = charge;
                ball.player = player;
                ball.transform.SetParent(null);
                
                executing = false;
                timer = 0;
                exed = 0;
                charge = 0;
                player.controlInfo.specialSkillExecutable = true;
                player.controlInfo.attackable = true;
                player.controlInfo.moveable = true;
                player.controlInfo.jumpable = true;
                
                ball.go = true;
                ball = null;
                
                buff.registrarTarget(player);
            }
            if (timer > exeTimer[exed] && exed<charge)
            {
                exed += 1;
                Destroy(Instantiate(chargeEffect, ball.transform).gameObject, 1);
                MultiplyEmissionRate(ball.transform.Find("Electricity"), 1.7f);
                MultiplyEmissionRate(ball.transform.Find("ParticlesIn"), 2);
            }
        }

        public override string skillName => "번개 압축";

        public override string description =>
            "번개를 압축하여 발사하고 명중한 적에게는 전하 충전 효과를 부여한다. 최대 2번의 추가 입력으로 더 강한 공격을 날릴 수 있다. 전하 충전 효과가 부여된 적은 피해를 입거나 효과의 지속시간이 종료될 경우 추가 피해를 입는다. 스킬 피해에는 적용되지 않으며, 추가 피해는 스킬 피해 판정으로 적용된다. ";

        public override bool active => true;
        public override float timeleft { get; set; }

        public override void execute()
        {
            if (!executing)
            {
                executing = true;
                
                ball = Instantiate(electricBall);
                ball.transform.position = player.transform.position + new Vector3(0, 1, 0);
                Destroy(Instantiate(chargeEffect, ball.transform).gameObject, 1);

                player.controlInfo.specialSkillExecutable = false;
                player.controlInfo.attackable = false;
                player.controlInfo.moveable = false;
                player.controlInfo.jumpable = false;
            }
            else
            {
                if (charge < 2 && exeTimer[charge]-sunInput[charge]<timer && timer<exeTimer[charge+1])
                {
                    charge += 1;
                }
                else
                {
                }
            }
        }

        private void MultiplyEmissionRate(Transform target, float emissionRate)
        {
            if (target)
            {
                ParticleSystem ps = target.GetComponent<ParticleSystem>();
                if (ps)
                {
                    var emission = ps.emission;
                    var rate = emission.rateOverTime;
                    emission.rateOverTime = new ParticleSystem.MinMaxCurve(rate.constant * emissionRate);
                }
            }
        }
    }
}