using System;
using System.Collections.Generic;
using GameBackend;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Effects.SkillEffects.FireMirror
{
    public class FireMirror : SkillEffect
    {
        private List<GameObject> targets;
        public Mirror mirror;

        private void Start()
        {
            Mirror before = null;
            int count = 0;
            foreach (var pos in this.getPoints(this.transform.position, 3f, 10))
            {
                var t = Instantiate(mirror);
                t.before = before;
                before = t;
                t.count = count;
                count++;
                t.center=this.transform.position;
                t.finish = pos;
            }
        }

        protected override void update(float deltaTime)
        {
            
        }
        
        private List<Vector2> getPoints(Vector2 center, float r, int count)
        {
            List<Vector2> result = new List<Vector2>();
            float nowAngle=Random.value*Mathf.PI*2;
            
            for (int i = 0; i < count-1; i++)
            {
                float angle = Random.value-0.5f;
                angle *= 4*angle;
                result.Add(center+r*new Vector2(Mathf.Cos(nowAngle), Mathf.Sin(nowAngle)));
                nowAngle += Mathf.PI+angle;
            }
            result.Add(center+r*new Vector2(Mathf.Cos(nowAngle), Mathf.Sin(nowAngle)));
            
            return result;
        }
    }
}