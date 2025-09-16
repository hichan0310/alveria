using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using NUnit.Framework;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.MoonSlash
{
    public class MoonSlashEffect : SkillEffect
    {
        private Finish finish;
        private Collider2D finishCollider;
        private Collider2D thisCollider;

        private Entity _player;
        private PlayerStatus stat;

        public Entity player
        {
            get => _player;
            set
            {
                _player = value;
                stat = _player.status;
            }
        }

        private int counter = 0;

        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.iceAttack, AtkTags.normalAttack };
        private float[] elementStack = new float[Tag.elementTypeCount];

        private void Start()
        {
            TimeManager.timeRate /= 4096f;
            timeIgnore = true;
            finish = transform.GetChild(0).GetComponent<Finish>();
            finish.player = player;
            finishCollider = finish.GetComponent<Collider2D>();
            thisCollider = gameObject.GetComponent<Collider2D>();
            elementStack[(int)ElementType.ice] = 0.05f;
        }

        protected override void update(float deltaTime)
        {
            timer += deltaTime;
            if (counter < 5)
            {
                if (counter * 0.05f < timer)
                {
                    counter++;
                    foreach (var col in getTouchedColliders(thisCollider))
                    {
                        attack(col);
                    }
                }
            }
            else if (timer >= 1f && counter < 6)
            {
                counter++;
                foreach (var col in getTouchedColliders(finishCollider))
                {
                    finish.attack(col);
                }
            }
            else if (timer >= 1.2f && counter < 7)
            {
                counter++;
                TimeManager.timeRate *= 4096f;
                Destroy(this.gameObject, 2);
            }
        }

        private void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (target == stat.entity) return;
            if (target)
            {
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 10);
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, player, target, tag, elementStack).trigger();
            }
        }
    }
}