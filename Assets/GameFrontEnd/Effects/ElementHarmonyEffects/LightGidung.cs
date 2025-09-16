using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class LightGidung : SkillEffect
    {
        public Entity attacker { get; set; }

        private Collider2D col;
        private Dictionary<Entity, float> hitCooldown = new Dictionary<Entity, float>();
        private float elapsedTime = 0f;
        
        private readonly List<AtkTags> atktag = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.elementharmony };

        LineRenderer lineRenderer;
        
        private void Start()
        {
            lineRenderer = GetComponent<LineRenderer>();
            col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false; // 0.1초 동안 비활성화
        }

        bool tmp=false;
        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            elapsedTime += deltaTime;

            // 0.1초 후 충돌 활성화
            if (col && !col.enabled && elapsedTime >= 0.1f)
            {
                col.enabled = true;
            }

            // 쿨타임 감소 처리
            var keys = new List<Entity>(hitCooldown.Keys);
            foreach (var entity in keys)
            {
                hitCooldown[entity] -= deltaTime;
                if (hitCooldown[entity] <= 0)
                {
                    hitCooldown.Remove(entity);
                }
            }

            if (timer > 1.7f)
            {
                this.lineRenderer.endWidth = timer<2?(timer - 2)/0.3f*2:0;
                this.lineRenderer.startWidth = timer<2?(timer - 2)/0.3f*2:0;
                this.col.enabled = false;
            }

            if (timer > 2 && !tmp)
            {
                tmp = true;
                foreach (var ps in GetComponentsInChildren<ParticleSystem>())
                {
                    ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if (!col.enabled) return;

            Entity target = other.gameObject.GetComponent<Entity>();
            if (target == null || target == attacker) return;

            // 내부 쿨 확인
            if (hitCooldown.ContainsKey(target)) return;

            var stat = attacker.status;
            var tag = this.atktag.ToList();
            var dmg=stat.calculateTrueDamage(tag, atkCoef: (float)stat.elementMastery / 10 + 30);
            new DmgGiveEvent(dmg, Vector3.up*0.1f, this.attacker, target, tag).trigger();

            // 쿨 등록
            hitCooldown[target] = 0.2f;
        }
    }
}