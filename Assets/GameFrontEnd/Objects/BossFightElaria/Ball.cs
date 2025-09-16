using System;
using GameBackend;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class Ball:SkillEffect
    {
        public Elaria elaria{get;set;}
        public WhiteB b;

        private void Start()
        {
            elaria.spawnBall(this);
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (timer >= 2.0f)
            {
                finish();
            }
        }

        private void finish()
        {
            for (int i = 0; i < 10; i++)
            {
                var tmp = Instantiate(b);
                tmp.transform.position=this.transform.position;
                tmp.angle=Random.value*Mathf.PI*2;
                tmp.elaria = elaria;
                destroy();
            }
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            Elaria elaria = other.gameObject.GetComponent<Elaria>();
            if (elaria != null)
            {
                elaria.shieldDmg(1);
            }
            destroy();
        }
    }
}