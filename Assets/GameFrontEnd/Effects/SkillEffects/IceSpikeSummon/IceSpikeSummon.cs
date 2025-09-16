using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameBackend.Skills.NormalSkill;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.IceSpikeSummon
{
    public class IceSpikeSummon : NormalSkill
    {
        public IceSpike iceSpike;
        private Queue<IceSpike> iceSpikes = new();
        protected readonly InvokeManager invokeManager = new();
        private float timer = 0;
        private DmgUp buff=new DmgUp();
        

        public override void eventActive<T>(T eventArgs)
        {
            if (eventArgs is DmgGiveEvent e)
            {
                buff.registrarTarget(player);
                if (e.atkTags.Contains(AtkTags.selfHit)) return;
                if (e.target == e.attacker) return;
                if (iceSpikes.Count == 0 || timer > 0) return;
                timer = 0.05f;
                var ice = iceSpikes.Dequeue();
                ice.target = e.target.gameObject;
            }
        }

        public override void update(float deltaTime, Entity entity)
        {
            invokeManager.update(deltaTime);
            timer -= deltaTime;
            if (timer < 0) timer = 0;
            while (iceSpikes.Count > 100)
            {
                Destroy(iceSpikes.Dequeue().gameObject);
            }
        }

        public override string skillName { get; }
        public override string description { get; }
        public override bool active { get; }
        public override float timeleft { get; set; }

        public override void execute()
        {
            for (int i = 0; i < 50; i++)
            {
                this.invokeManager.invoke(summon, new List<object>() { i }, Random.value);
            }
        }

        private void summon(List<object> args)
        {
            int i = (int)args[0];
            var ice = Instantiate(iceSpike);
            ice.player = player;
            ice.number = i;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = 5 * Mathf.Sqrt(Random.Range(0f, 1f));
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            float rotation = Random.Range(0, 360);
            ice.angle = rotation;
            ice.transform.position = player.transform.position + (Vector3)offset;

            iceSpikes.Enqueue(ice);
        }

        private class DmgUp:BuffStackLimited
        {
            protected override float defaultTime => 5;
            protected override int limitStack => 30;
            public override void buffStatus(PlayerStatus status)
            {
                status.dmgUp[(int)AtkTags.iceAttack]+=getStack(status.entity);
            }

            public override void eventActive<T>(T eventArgs)
            {
                
            }
            
            public override void update(float deltaTime, Entity entity)
            {
                if (!this.targets.ContainsKey(entity)) return;
                targets[entity].time -= deltaTime;
                if (targets[entity].time <= 0)
                {
                    removeTarget(entity);
                }
            }
        }
    }
}