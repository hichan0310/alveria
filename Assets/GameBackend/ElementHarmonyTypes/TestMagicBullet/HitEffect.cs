using System;
using GameBackend.Events;
using GameFrontEnd.Objects;
using UnityEngine;

namespace GameBackend.Wands.basicWand
{
    public class HitEffect:SkillEffect
    {
        public DmgGiveEvent info { get; set; }

        private void Start()
        {
            timeIgnore=true;
            Invoke("destroy", 0.3f);

            var selfCollider = GetComponent<CircleCollider2D>();
            var filter = new ContactFilter2D
            {
                useLayerMask = true,
                useTriggers = true
            };
            filter.SetLayerMask(LayerMask.GetMask("Enemy"));

            Physics2D.SyncTransforms(); // 위치 동기화
            Collider2D[] results = new Collider2D[10];
            int count = selfCollider.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var hit = results[i];
                Entity e=hit.GetComponent<Entity>();
                if (e != null && e is not PlayerObjectMagic)
                {
                    info.target = e;
                    info.trigger();
                }
            }
        }

        private bool check=false;

        private void FixedUpdate()
        {
            if (check) return;
            

            check = true;
        }

        protected override void update(float deltaTime)
        {
            
        }
    }
}