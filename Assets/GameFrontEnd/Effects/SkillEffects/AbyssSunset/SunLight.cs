using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Effects.SkillEffects.AbyssSunset
{
    public class SunLight:SkillEffect
    {
        private Light2D light;
        private int count = 0;
        public PlayerStatus stat;

        public GameObject abyss;
        private Collider2D abyssCollider;
        
        public FireBullets bullet;
        public float emition;
        private float nowEmit = 0;
        
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.shadowAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];

        private void Start()
        {
            elementStack[(int)ElementType.shadow] = 0.5f;
            transform.SetParent(MainCamera.instance.transform);
            transform.localPosition = Vector3.up*5.5f+Vector3.forward;
            light = gameObject.GetComponent<Light2D>();
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (count == 0)
            {
                light.pointLightInnerAngle += deltaTime * 270;
                if (timer >= 1)
                {
                    count++;
                }
            }

            if (timer < 11)
            {
                nowEmit += deltaTime*emition;
                while (nowEmit>=1)
                {
                    nowEmit -= 1;
                    var tmp = Instantiate(bullet);
                    tmp.transform.position = transform.position+Vector3.forward*100;
                    tmp.angle = -Random.value * Mathf.PI;
                    tmp.stat=this.stat;
                }
            }

            if (count == 1 && timer >= 1)
            {
                count++;
                var tmp = Instantiate(abyss, transform);
                Destroy(tmp, 2); 
                abyssCollider = tmp.gameObject.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(abyssCollider))
                {
                    attack(col);
                }
            }
            else if (count == 2 && timer >= 3.5f)
            {
                count++;
                var tmp = Instantiate(abyss, transform);
                Destroy(tmp, 2); 
                abyssCollider = tmp.gameObject.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(abyssCollider))
                {
                    attack(col);
                }
            }
            else if (count == 3 && timer >= 6f)
            {
                count++;
                var tmp = Instantiate(abyss, transform);
                Destroy(tmp, 2); 
                abyssCollider = tmp.gameObject.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(abyssCollider))
                {
                    attack(col);
                }
            }
            else if (count == 4 && timer >= 8.5f)
            {
                count++;
                var tmp = Instantiate(abyss, transform);
                Destroy(tmp, 2); 
                abyssCollider = tmp.gameObject.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(abyssCollider))
                {
                    attack(col);
                }
            }
            else if (count == 5 && timer >= 11f)
            {
                count++;
                var tmp = Instantiate(abyss, transform);
                Destroy(tmp, 2); 
                abyssCollider = tmp.gameObject.GetComponent<Collider2D>();
                foreach (var col in getTouchedColliders(abyssCollider))
                {
                    attack(col);
                }
            }
            else if (count == 6 && timer >= 13f)
            {
                Destroy(gameObject);
            }
        }

        private void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (!target) return;
            if (target == stat.entity) return;
            if (target)
            {
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 130);
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, stat.entity, target, tag, elementStack).trigger();
            }
        }
    }
}