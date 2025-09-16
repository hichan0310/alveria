using System.Collections.Generic;
using GameBackend.Events;
using GameBackend.Wands.basicWand;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes.TestMagicBullet
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TestMagicBullet:SkillEffect
    {
        Rigidbody2D rb;
        public ElementType elementType;
        public GameObject target;

        DmgGiveEvent dmgInfo;
        private float[] element;
        private List<AtkTags> tag;
        public HitEffect hitEffect;
        private float speed=0;
        private float maxSpeed=20;
        private Vector3 direction;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            element = new float[Tag.elementTypeCount];
            element[(int)elementType] = 1;
            tag = new List<AtkTags>();
            switch (elementType)
            {
                case ElementType.fire:
                    tag.Add(AtkTags.fireAttack);
                    break;
                case ElementType.ice:
                    tag.Add(AtkTags.iceAttack);
                    break;
                case ElementType.water:
                    tag.Add(AtkTags.waterAttack);
                    break;
                case ElementType.lightning:
                    tag.Add(AtkTags.lightningAttack);
                    break;
                case ElementType.wind:
                    tag.Add(AtkTags.windAttack);
                    break;
                case ElementType.shadow:
                    tag.Add(AtkTags.shadowAttack);
                    break;
            }
            dmgInfo = new DmgGiveEvent(TestPlayerData.instance.status.calculateTrueDamage(tag, atkCoef:100), Vector3.zero, TestPlayerData.instance, null, tag, element);
            direction=target.transform.position - transform.position;
            direction.Normalize();
        }

        bool check=false;
        
        protected override void update(float deltaTime)
        {
            if(check) return;
            timer+=deltaTime;
            speed = Mathf.Min(maxSpeed, speed + deltaTime * 50);
            rb.linearVelocity = direction * speed;
            if (this.timer > 0.7f)
            {
                finish();
            }
        }

        private void finish()
        {
            check=true;
            hitEffect = Instantiate(hitEffect);
            hitEffect.transform.position = this.transform.position;
            dmgInfo.force = this.direction * 0.6f;
            hitEffect.info = dmgInfo;
            Destroy(gameObject);
        }

        protected void OnCollisionEnter2D(Collision2D other)
        {
            finish();
        }
    }
}



