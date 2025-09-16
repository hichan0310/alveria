using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Skills.NormalSkill;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Effects.SkillEffects.Meteor
{
    public class Meteor : NormalSkill
    {
        public MeteorSmall small;
        public MeteorBig big;
        protected readonly InvokeManager invokeManager = new();


        public override void eventActive<T>(T eventArgs)
        {
        }

        public override void update(float deltaTime, Entity entity)
        {
            invokeManager.update(deltaTime);
        }

        public override string skillName { get; }
        public override string description { get; }
        public override bool active { get; }
        public override float timeleft { get; set; }

        public override void execute()
        {
            for (int i = 0; i < 30; i++)
            {
                this.invokeManager.invoke(summon, new List<object>(){}, i*0.2f);
            }
            invokeManager.invoke(summonBig, new List<object>(){}, 2.5f);
        }

        private void summon(List<object> args)
        {
            var x = Random.Range(-3f, 3f);
            var sm = Instantiate(small);
            sm.stat = this.player.status;
            sm.transform.position = Vector3.up * 10 + player.transform.position + Vector3.right * x;
        }

        private void summonBig(List<object> args)
        {
            var b = Instantiate(big);
            b.stat = this.player.status;
            b.transform.position = this.player.transform.position + Vector3.up * 17f;
        }
    }
}