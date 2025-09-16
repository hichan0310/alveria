using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend.Events;
using GameFrontEnd.Objects;
using NUnit.Framework;
using UnityEngine;

namespace GameBackend.Wands.basicWand
{
    public class basicWand:Wand
    {
        public override float beforeDelay => 0.1f; 
        public override float afterDelay => 0.2f;
        
        public BasicMagic magic;
        private List<AtkTags> atkTags = new List<AtkTags> { AtkTags.normalAttack, AtkTags.fireAttack};
        private float[] elementStack = new float[Tag.elementTypeCount];


        private void Awake()
        {
            // elementStack[(int)ElementType.fire] = 1;
            // elementStack[(int)ElementType.ice] = 1;
        }

        public override void normalAttack(Vector3 target)
        {
            BasicMagic m=Instantiate(magic);
            m.transform.position = this.transform.position;
            m.targetPos = target;
            var tag = atkTags.ToList();
            m.dmgInfo = new DmgGiveEvent(
                player.status.calculateTrueDamage(tag, atkCoef:100),
                Vector3.zero, player, null, tag, elementStack
            );
            
            new NormalAttackExecuteEvent(this.player, atkTags).trigger();
        }

        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void update(float deltaTime, Entity entity)
        {
            
        }
    }
}