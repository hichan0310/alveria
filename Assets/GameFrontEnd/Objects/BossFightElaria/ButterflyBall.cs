using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using NUnit.Framework;
using UnityEngine;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class ButterflyBall:SkillEffect
    {
        public GameObject target;
        public Vector3 targetPos=Vector3.zero;
        public Butterfly butterfly;
        private float spawnAccumulator = 0f;
        public float rate = 15f; // 초당 몇 개 생성
        private float v = 0;
        private Vector3 direction;
        private bool fin = false;
        private float finTimer = 0;

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (timer < 5)
            {
                spawnAccumulator += rate * deltaTime; // 생성해야 할 "개수"

                while (spawnAccumulator >= 1f)
                {
                    Butterfly tmp = Instantiate(butterfly);
                    tmp.transform.position = transform.position;

                    float angle = (1f + Random.value) * Mathf.PI / 2;
                    if (Random.value < 0.5f)
                        angle *= -1;

                    tmp.target=this.target;
                    tmp.targetPos=this.targetPos;

                    Vector3 dir = (!target)?(targetPos-transform.position):(target.transform.position - transform.position);
                    tmp.angle = Mathf.Atan2(dir.y, dir.x) + angle;

                    spawnAccumulator -= 1f;
                }
            }
            else
            {
                v+=deltaTime;
                Vector3 dir = (!target)
                    ? (targetPos - transform.position)
                    : (target.transform.position - transform.position);
                dir.z = 0;
                if (fin)
                {
                    dir = direction;
                    finTimer+=deltaTime;
                }
                else if (dir.magnitude < 2f || timer > 9)
                {
                    direction = dir;
                    fin = true;
                }
                dir.Normalize();
                this.transform.position += dir * (v * deltaTime);
                if (finTimer > 5f)
                {
                    destroy();
                }
            }
        }
        
        
        private List<Entity> entities = new();
        
        protected override void OnTriggerEnter2D(Collider2D other)
        {
            base.OnTriggerEnter2D(other);
            Entity e = other.GetComponent<Entity>();
            if (!e) return;
            if(entities.Contains(e)) return;
            entities.Add(e);
            new DmgGiveEvent(5000, Vector3.zero, EmptyEntity.Instance, e,
                new List<AtkTags> { AtkTags.lightningAttack, AtkTags.normalSkill }).trigger();
        }
    }
}