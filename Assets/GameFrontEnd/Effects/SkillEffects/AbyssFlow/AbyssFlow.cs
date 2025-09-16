using GameBackend;
using GameBackend.Skills.NormalSkill;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class AbyssFlow : NormalSkill
    {
        private float timer = 0;
        private bool executing = false;
        private int charge = 0;
        private int exed = 0;
        public GameObject chargeEffect;
        public Storm stormEffect;
        public Boom boomEffect;
        public PullOnce pullOnceEffect;
        public AbyssBullet abyssBullet;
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
                timer += deltaTime;
            }

            if (timer > endTimer[charge])
            {
                player.stopMoving = false;
                if (charge == 0)
                {
                    var tmp = Instantiate(boomEffect);
                    tmp.transform.position = player.transform.position+Vector3.down;
                    tmp.stat = player.status;
                    player.controlInfo.specialSkillExecutable = true;
                    player.controlInfo.attackable = true;
                    player.controlInfo.moveable = true;
                    player.controlInfo.dashable = true;
                }
                else if (charge == 1)
                {
                    var tmp = Instantiate(pullOnceEffect);
                    tmp.transform.position = player.transform.position;
                    tmp.stat = player.status;
                    player.controlInfo.specialSkillExecutable = true;
                    player.controlInfo.attackable = true;
                    player.controlInfo.moveable = true;
                    player.controlInfo.dashable = true;
                }
                else if (charge == 2)
                {
                    player.rb.linearVelocity = Vector2.down * 20;
                    Invoke("summonStorm", 0.1f); // 원래는 쓰면 안 되지만 PlayerObject를 조작하는 거라서 가능함
                    player.controlInfo.dashable = true;
                }
                
                executing = false;
                timer = 0;
                exed = 0;
                charge = 0;
            }

            if (timer > exeTimer[exed] && exed < charge)
            {
                exed += 1;
                Destroy(Instantiate(chargeEffect, player.transform).gameObject, 1);
                summonBullets();
            }
        }

        private void summonStorm()
        {
            var tmp = Instantiate(stormEffect);
            tmp.transform.position = player.transform.position+Vector3.down;
            tmp.stat = player.status;
            player.controlInfo.specialSkillExecutable = true;
            player.controlInfo.attackable = true;
            player.controlInfo.moveable = true;
            player.rb.linearVelocity = Vector2.up * 10;
        }

        private void summonBullets()
        {
            for (int i = 0; i < 5; i++)
            {
                var tmp = Instantiate(abyssBullet);
                tmp.transform.position = player.transform.position;
                tmp.stat = player.status;
            }
        }

        public override string skillName { get; }
        public override string description { get; }
        public override bool active { get; }
        public override float timeleft { get; set; }

        public override void execute()
        {
            if (!executing)
            {
                executing = true;
                player.stopMoving = true;
                Destroy(Instantiate(chargeEffect, player.transform).gameObject, 1);
                summonBullets();

                player.controlInfo.specialSkillExecutable = false;
                player.controlInfo.attackable = false;
                player.controlInfo.moveable = false;
                player.controlInfo.dashable = false;
            }
            else
            {
                if (charge < 2 && exeTimer[charge] - sunInput[charge] < timer && timer < exeTimer[charge + 1])
                {
                    charge += 1;
                }
                else
                {
                }
            }
        }
    }
}