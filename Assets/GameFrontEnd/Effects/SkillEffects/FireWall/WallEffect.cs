using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using GameBackend.Wands.basicWand;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.FireWall
{
    public class WallEffect:SkillEffect
    {
        private int count1 = 1;
        private int count2 = 0;
        private bool finished = false;
        private Collider2D hitCollider;
        private Collider2D elementStackArea;
        private ParticleSystem particleSystem;
        public Entity player { get; set; }
        public PlayerStatus stat { get; set; }
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        private AtkUp buff = new AtkUp();
        
        private void Start()
        {
            hitCollider = transform.Find("HitArea").GetComponent<Collider2D>();
            elementStackArea = transform.Find("FireStackArea").GetComponent<Collider2D>();
            particleSystem = GetComponent<ParticleSystem>();
            elementStack[(int)ElementType.fire] = 0.05f;
            
            foreach (var col in getTouchedColliders(elementStackArea))
            {
                var e = col.gameObject.GetComponent<Entity>();
                if(e == player) continue;
                if (e)
                {
                    var tag = atkTags.ToList();
                    var dmg=stat.calculateTrueDamage(tag, atkCoef:100);
                    new DmgGiveEvent(dmg, Vector3.up*0.1f, player, e, tag).trigger();
                }
            }
            buff.pos=this.transform;
            buff.registrarTarget(player);
        }

        protected override void update(float deltaTime)
        {
            if(finished) return;
            timer += deltaTime;
            if (timer > 10)
            {
                finished = true;
                particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                buff.removeSelf();
                Destroy(gameObject, 1);
            }
            else
            {
                if (count1 * 0.3 < timer)
                {
                    count1++;
                    foreach (var col in getTouchedColliders(hitCollider))
                    {
                        attackHit(col);
                    }
                }

                if (count2 * 0.1 < timer)
                {
                    count2++;
                    foreach (var col in getTouchedColliders(elementStackArea))
                    {
                        attackElement(col);
                    }
                }
            }
        }

        private void attackHit(Collider2D col)
        {
            var e = col.gameObject.GetComponent<Entity>();
            if(e == player) return;
            if (e)
            {
                var tag = atkTags.ToList();
                var dmg=stat.calculateTrueDamage(tag, atkCoef:10);
                new DmgGiveEvent(dmg, Vector3.up*0.1f, player, e, tag).trigger();
            }
        }

        private void attackElement(Collider2D col)
        {
            var e = col.gameObject.GetComponent<Entity>();
            if(e == player) return;
            if (e)
            {
                new DmgGiveEvent(0, Vector3.zero, player, e, atkTags, elementStack).trigger();
            }
        }
        
        private class AtkUp : BuffOnce
        {
            public Transform pos;
            public override void buffStatus(PlayerStatus status)
            {
                if (pos.position.x - 15 < status.entity.transform.position.x && status.entity.transform.position.x < pos.position.x + 15)
                {
                    status.increaseAtk += 20;
                }
            }

            public override void eventActive<T>(T eventArgs)
            {
                
            }
        }
    }
}