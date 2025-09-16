using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class Steem : SkillEffect
    {
        public Entity attacker { get; set; }

        private Collider2D col;
        private Dictionary<Entity, float> hitCooldown = new Dictionary<Entity, float>();

        private List<AtkTags> atktag = new List<AtkTags>() { AtkTags.waterAttack, AtkTags.elementharmony };
        private float[] elements = new float[Tag.elementTypeCount];
        private bool particlesStopped = false;

        private void Start()
        {
            elements[(int)ElementType.water] = 0.05f;
            col = GetComponent<Collider2D>();
            if (col != null)
                col.enabled = true; // 충돌 비활성화 후 일정 시간 후 활성화
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;

            // 대상별 내부 쿨다운 관리
            var keys = new List<Entity>(hitCooldown.Keys);
            foreach (var entity in keys)
            {
                hitCooldown[entity] -= deltaTime;
                if (hitCooldown[entity] <= 0)
                {
                    hitCooldown.Remove(entity);
                }
            }

            // 3초 경과: 파티클 정지
            if (!particlesStopped && timer >= 3f)
            {
                particlesStopped = true;
                foreach (var ps in GetComponentsInChildren<ParticleSystem>())
                {
                    ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
                col.enabled = false;
            }

            // 4초 경과: 오브젝트 제거
            if (timer >= 4f)
            {
                Destroy(this.gameObject);
            }
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if (!col.enabled) return;

            Entity target = other.gameObject.GetComponent<Entity>();
            if (target == null || target == attacker) return;

            if (hitCooldown.ContainsKey(target)) return;

            var stat = attacker.status;
            var tag = atktag.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: (float)stat.elementMastery / 10 + 10);
            new DmgGiveEvent(dmg, Vector3.up * 0.1f, this.attacker, target, tag, elements).trigger();

            // 내부 쿨: 0.3초
            hitCooldown[target] = 0.3f;
        }
    }
}
