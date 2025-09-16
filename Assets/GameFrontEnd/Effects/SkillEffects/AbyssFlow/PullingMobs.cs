using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.AbyssFlow
{
    public class PullingMobs:SkillEffect
    {
        private Collider2D mainHit;
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.pullingMobs };
        public Entity entity { get; set; }
        private Collider2D collider;
        private List<GameObject> hitObjects = new List<GameObject>();

        private void Start()
        {
            collider = GetComponent<Collider2D>();
        }


        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (timer > 0.3f)
            {
                timer -= 0.3f;
                collider.enabled = true;
            }
            else if (timer > 0.1f)
            {
                collider.enabled = false;
                hitObjects = new List<GameObject>();
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (hitObjects.Contains(other.gameObject)) return;
            hitObjects.Add(other.gameObject);
            var e = other.gameObject.GetComponent<Entity>();
            if (e == null) return;
            if (e == entity) return;
            float force = (this.transform.position.x > other.transform.position.x) ? 0.3f : -0.3f;
            new DmgGiveEvent(0, force*Vector3.right*TimeManager.deltaTime, entity, e, atkTags);
        }
    }
}