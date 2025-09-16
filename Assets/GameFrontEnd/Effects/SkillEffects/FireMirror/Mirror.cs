using System;
using GameBackend;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.FireMirror
{
    public class Mirror : SkillEffect
    {
        LineRenderer line;
        public Mirror before { get; set; } = null;
        public int count { get; set; }
        public Vector3 center { get; set; }
        public Vector3 finish { get; set; }

        private float interval = 0.1f;

        private void Start()
        {
            line = gameObject.GetComponent<LineRenderer>();
            line.startWidth = 0.5f;
            line.endWidth = 0.5f;
            timer = -interval * count;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            checkMove(0, interval*5, center, finish);
            if (!before) return;
            
            if (timer >= 0)
            {
                float t=timer;
                if (timer > interval) t = interval;
                
                line.SetPosition(0, before.transform.position);
                line.SetPosition(1, (t * this.transform.position + (interval - t) * before.transform.position) / interval);
            }
        }
    }
}