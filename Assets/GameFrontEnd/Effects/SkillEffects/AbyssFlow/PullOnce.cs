using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class PullOnce:SkillEffect
    {
        public PlayerStatus stat { get; set; }
        private List<GameObject> hitObjects = new List<GameObject>();
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.windAttack, AtkTags.normalSkill };
        private float[] element=new float[Tag.elementTypeCount];
        private Collider2D col;
        private int count = 0;
        
        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (count == 0 && timer >= 0.3f)
            {
                count++;
                col.enabled = false;
            }
            else if (timer >= 1)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            col = GetComponent<Collider2D>();
            element[(int)ElementType.wind] = 1;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (hitObjects.Contains(other.gameObject)) return;
            hitObjects.Add(other.gameObject);
            var e = other.gameObject.GetComponent<Entity>();
            if (e == null) return;
            if (e == stat.entity) return;

            var tag = atkTags.ToList();
            var dmg = stat.calculateTrueDamage(tag, atkCoef: 200);
            float force = (this.transform.position.x > other.transform.position.x) ? 1 : -1;
            new DmgGiveEvent(dmg, force*Vector3.right, stat.entity, e, atkTags, element).trigger();
        }
    }
}