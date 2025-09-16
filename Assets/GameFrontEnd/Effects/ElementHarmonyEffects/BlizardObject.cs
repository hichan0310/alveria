using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class BlizardObject : SkillEffect
    {
        public DmgGiveEvent dmgGiveEvent;
        public Vector3 center { get; set; }
        private float internalCooldown = 0.2f; // 내부 쿨다운 시간(초)
        private Dictionary<int, float> lastDamageTimeByEntity = new Dictionary<int, float>(); // 각 Entity별 마지막 피해 시간 추적

        private void Start()
        {
            this.dmgGiveEvent.elementsStack[(int)ElementType.ice]=1f/50;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (timer >= 3)
            {
                this.GetComponent<ParticleSystem>().Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }

            if (timer >= 3.5f)
            {
                this.GetComponent<Collider2D>().enabled = false;
            }

            if (timer >= 4)
            {
                destroy();
            }
        }
        
        private void OnCollisionStay2D(Collision2D other)
        {
            Entity e = other.gameObject.GetComponent<Entity>();
            if (e == null) return;
            
            int entityId = e.GetInstanceID(); // Entity의 고유 ID 가져오기
            float currentTime = Time.time;
            
            // 해당 Entity에 마지막으로 피해를 입힌 시간 확인
            if (lastDamageTimeByEntity.TryGetValue(entityId, out float lastDamageTime))
            {
                // 쿨다운 시간이 지나지 않았으면 피해를 입히지 않음
                if (currentTime - lastDamageTime < internalCooldown)
                {
                    return;
                }
            }
            
            // 피해 입히기
            dmgGiveEvent.target = e;
            Vector3 pos = other.transform.position;
            pos.z = 0;
            dmgGiveEvent.force = (center - pos).normalized / 2;
            
            dmgGiveEvent.trigger();
            
            // 마지막 피해 시간 업데이트
            lastDamageTimeByEntity[entityId] = currentTime;
        }
        
        // 스킬 효과가 끝날 때 Dictionary 정리 (선택적)
        private void OnDestroy()
        {
            lastDamageTimeByEntity.Clear();
        }
    }
}