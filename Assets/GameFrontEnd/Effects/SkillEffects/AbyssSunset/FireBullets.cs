using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssSunset
{
    public class FireBullets : SkillEffect
    {
        public PlayerStatus stat;
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        private Rigidbody2D rb;
        public float angle { get; set; }
        public float velocity = 10;
        public Entity target { get; set; }

        public GameObject hit;
        private Collider2D hitCollider;

        private void Start()
        {
            elementStack[(int)ElementType.fire] = 0.05f;
            rb = gameObject.GetComponent<Rigidbody2D>();
            rb.rotation = angle * Mathf.Rad2Deg;
        }

        protected override void update(float deltaTime)
        {
            if (timer < 0.3f)
            {
                timer += deltaTime;
                rb.linearVelocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * velocity;
                if (timer >= 0.3f)
                {
                    target = getNearestEnemy(this.transform.position);
                }
            }
            else
            {
                if (timer >= 6f)
                {
                    target = getNearestEnemy(this.transform.position);
                }
                
                timer += deltaTime;
                Vector2 dir = target.transform.position - this.transform.position;
                var diff = Mathf.Atan2(dir.y, dir.x) - angle;
                if (diff > Mathf.PI) diff -= 2 * Mathf.PI;
                else if (diff < -Mathf.PI) diff += 2 * Mathf.PI;
                if (diff < 0)
                {
                    angle += deltaTime * (1f+timer>5f?5f:1f+timer);
                }
                else
                {
                    angle -= deltaTime * (1f+timer>5f?5f:1f+timer);
                }

                rb.rotation = (angle + Mathf.PI) * Mathf.Rad2Deg;
            }

            rb.linearVelocity = new Vector2(Mathf.Cos(angle + Mathf.PI), Mathf.Sin(angle + Mathf.PI)) * (velocity * TimeManager.timeRate);

            if (timer >= 8f)
            {
                var tmp = Instantiate(hit);
                tmp.transform.position = transform.position;
                hitCollider = tmp.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(hitCollider))
                {
                    attack(col);
                }
                Destroy(tmp.gameObject, 1);
                Destroy(gameObject);
            }
        }

        private Entity getNearestEnemy(Vector2 position)
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Enemy");
            Entity nearest = null;
            float minDistance = float.MaxValue;

            foreach (GameObject player in players)
            {
                var e = player.GetComponent<Entity>();
                if (!e) continue;
                float distance = Vector2.Distance(position, e.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = e;
                }
            }

            return nearest;
        }

        protected override void OnTriggerEnter2D(Collider2D other)
        {
            var tmp = Instantiate(hit);
            tmp.transform.position = transform.position;
            hitCollider = tmp.GetComponent<Collider2D>();
            foreach (var col in getTouchedColliders(hitCollider))
            {
                attack(col);
            }
            Destroy(tmp.gameObject, 1);
            Destroy(gameObject);
        }

        private void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (!target) return;
            if (target == stat.entity) return;
            if (target)
            {
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 15);
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, stat.entity, target, tag, elementStack).trigger();
            }
        }
    }
}