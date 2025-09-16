using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.MoonSlash
{
    public class Finish:MonoBehaviour
    {
        private Entity _player;
        private PlayerStatus stat;
        
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.iceAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        
        public Entity player
        {
            get=>_player;
            set
            {
                _player = value;
                stat = _player.status;
                stat.crit += 50;
            }
        }

        private void Start()
        {
            elementStack[(int)ElementType.ice] = 1f;
        }

        public void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (target == stat.entity) return;
            if (target != null)
            {
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 1000);
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, player, target, tag, elementStack).trigger();
            }
        }
    }
}