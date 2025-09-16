using System;
using GameBackend;
using GameBackend.Status;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameFrontEnd.Effects.SkillEffects.Meteor
{
    public class MeteorBig : SkillEffect
    {
        private Rigidbody2D rb;
        private int count = 0;
        public MeteorLight meteorLight;
        private MeteorLight meteorLightObj;
        public PlayerStatus stat { get; set; }
        private float v;

        private void Start()
        {
            timeIgnore = true;
            rb = gameObject.GetComponent<Rigidbody2D>();
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            
            if (count == 0)
            {
                count++;
                rb.linearVelocityY = -3;
            }
            else if (count == 1 && timer >= 5f)
            {
                count++;
                rb.linearVelocityY = -1;
                TimeManager.timeRate /= 4096;
                meteorLightObj = Instantiate(meteorLight);
                meteorLightObj.transform.position = this.transform.position;
                meteorLightObj.stat = stat;
                timer = 0;
            }
            else if (count == 2 && timer >= 1.5f)
            {
                count++;
                rb.linearVelocityY = 0;
                TimeManager.timeRate *= 4096;
                meteorLightObj.off = true;
                Destroy(gameObject);
                Destroy(meteorLightObj.gameObject, 0.1f);
            }
        }
    }
}