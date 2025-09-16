using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class Elaria:Entity
    {
        public PlayerObjectMagic playerObject;
        
        private int shield { get; set; } = 100;

        public void shieldDmg(int damage)
        {
            this.shield -= damage;
            if(this.shield < 0) this.shield = 0; 
        }
        
        private int phase = 1;
        
        public RedBall redBall;

        protected override void Start()
        {
            base.Start();
            if(statusData is PlayerStatus data) data.limitedHp = (float)3/4;
        }

        public void phaseUp()
        {
            phase++;
            if(statusData is PlayerStatus data) data.limitedHp = (float)(4 - phase) / 4;
            this.shield = 100;
        }

        public void spawnBall(Ball ball)
        {
            this.invokeManager.invoke(iv, new List<object>(){ball}, 0.2f);
        }

        private void iv(List<object> objs)
        {
            if (objs[0] is Ball ball)
            {
                var rb = Instantiate(redBall);
                rb.ball = ball;
                rb.transform.position = this.transform.position;
                rb.elaria = this;
            }
        }

        protected override void update(float deltaTime)
        {
            base.update(deltaTime);
        }


        public override bool dmgtake(DmgGiveEvent dmg)
        {
            if (shield > 0) return false;
            
            bool flag=base.dmgtake(dmg);
            
            if(flag) phaseUp();
            
            return flag;
        }
    }
}