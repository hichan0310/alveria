using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class Butterfly:SkillEffect
    {
        public GameObject target { get; set; }
        public Vector3 targetPos { get; set; }
        public float angle {get; set; }
        public float homingAngle { get; set; }=Mathf.PI*4;
        private bool fin = false;
        private float destroyTimer=0;
        private float speed = 4;



        private float balance_homingTime = 0.6f;
        
        
        

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (timer > 0.3)
            {
                speed+=deltaTime*10;
            }
            this.transform.position = transform.position+new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * (speed * deltaTime);
            if (timer < 0.1) return;
            if (destroyTimer >= 4) destroy();
            if (fin)
            {
                destroyTimer += deltaTime;
                return;
            }
            this.transform.rotation = Quaternion.Euler(0,0,angle*Mathf.Rad2Deg);
            var direction = (target)?(target.transform.position - this.transform.position):(targetPos-this.transform.position);
            direction.z = 0;
            
            if (direction.magnitude < 0.7f || timer > balance_homingTime)
            {
                fin = true;
                return;
            }
            
            var tangent = direction.y / direction.x;
            var targetAngle = Mathf.Atan(tangent);
            if (direction.x < 0)
            {
                if (direction.y < 0) targetAngle -= Mathf.PI;
                else targetAngle += Mathf.PI;
            }
            if (Mathf.Sin(targetAngle-angle)>0) angle += homingAngle*deltaTime;
            else angle -= homingAngle*deltaTime;
        }

        protected void OnCollisionEnter (Collision other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                return;
            }
            Entity player = other.gameObject.GetComponent<Entity>();
            new DmgGiveEvent(100, Vector3.zero, EmptyEntity.Instance, player, new List<AtkTags> { AtkTags.notcriticalHit, AtkTags.lightningAttack}).trigger();
        }
    }
}