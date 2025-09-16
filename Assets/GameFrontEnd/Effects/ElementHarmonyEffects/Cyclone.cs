using System;
using GameBackend;
using UnityEngine;

namespace GameFrontEnd.Effects.ElementHarmonyEffects
{
    public class Cyclone : SkillEffect
    {
        public GameObject hitPrefab;
        public CycloneBullet bullet;

        private float angle = 0f;
        
        public Entity attacker { get; set; }

        private void Start()
        {
            for (int i = 0; i < 20; i++)
            {
                angle += Mathf.PI / 10;
                
                var b = Instantiate(bullet);
                b.startPos=this.transform.position;
                b.angle = angle;
                b.attacker=attacker;
            }
            
            Instantiate(hitPrefab, transform);
            Destroy(gameObject, 1);
        }

        protected override void update(float deltaTime)
        {
            
        }
    }
}