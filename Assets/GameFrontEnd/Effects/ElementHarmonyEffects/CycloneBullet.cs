using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using NUnit.Framework;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class CycloneBullet : SkillEffect
    {
        private float speed = 4f; // 항상 일정한 이동 속도
        private float scale = 0.15f;

        private float theta = 0f;
        public float angle { get; set; } = 0f;
        private Rigidbody2D rb;
        public Vector3 startPos { get; set; }
        
        public Entity attacker { get; set; }
        public List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.elementharmony, AtkTags.fireAttack };
        public ElementType elementType = ElementType.fire;
        private float[] elements = new float[Tag.elementTypeCount];

        private void Start()
        {
            rb = gameObject.GetComponent<Rigidbody2D>();
            elements[(int)elementType] = 1f/40;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            checkDestroy(1.5f);
            
            // ds/dθ = scale * sqrt(θ² + 1)
            float ds_dTheta = scale * Mathf.Sqrt(theta * theta + 1f);
            // dθ = speed·dt / (ds/dθ)
            float dTheta = speed * deltaTime / ds_dTheta;
            theta += dTheta;

            // 궤적 계산
            float ang = theta + angle;
            float r   = scale * theta;
            Vector3 offset = new Vector3(r * Mathf.Cos(ang), r * Mathf.Sin(ang), 0f);
            Vector3 nextPos = startPos + offset;

            // 이동 및 회전
            rb.MovePosition(nextPos);
            rb.MoveRotation(Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg));
        }
        
        private HashSet<GameObject> targets = new HashSet<GameObject>();

        private void OnCollisionStay2D(Collision2D other)
        {
            Entity entity = other.gameObject.GetComponent<Entity>();
            if(entity == null) return;
            if(targets.Contains(other.gameObject)) return;
            targets.Add(other.gameObject);

            var stat = attacker.status;
            int dmg = stat.calculateTrueDamage(atkTags, atkCoef: (float)(stat.elementMastery + 100) / 5);

            new DmgGiveEvent(dmg, Vector3.zero, attacker, entity, atkTags, elements).trigger();
        }
    }
}