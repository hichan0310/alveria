using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;

namespace GameFrontEnd.Effects.SkillEffects.MoonSlash
{
    public class Moon:SkillEffect
    {
        private Entity _player;
        public MoonSlashEffect effect;
        private Collider2D thisCollider;


        public Entity player
        {
            get=>_player;
            set => _player = value;
        }

        private int counter=1;
        
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.iceAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        
        private void Start()
        {
            timeIgnore = true;
            thisCollider = gameObject.GetComponent<Collider2D>();
            elementStack[(int)ElementType.ice] = 1f;
            elementStack[(int)ElementType.water] = 1f;
        }

        protected override void update(float deltaTime)
        {
            timer+=deltaTime;
            if (counter < 5)
            {
                if (counter * 0.8f < timer)
                {
                    counter++;
                    foreach (var col in getTouchedColliders(thisCollider))
                    {
                        attack(col);
                    }
                }
            }
            else if (timer >= 4f)
            {
                var eff = Instantiate(effect);
                eff.transform.position=this.transform.position;
                eff.player = this.player;
                Destroy(gameObject);
            }
        }

        private void attack(Collider2D other)
        {
            var target = other.gameObject.GetComponent<Entity>();
            if (target == player) return;

            if (target)
            {
                var tag = atkTags.ToList();
                var dmg = 0;
                new DmgGiveEvent(dmg, Vector3.back * 0.2f, player, target, tag, elementStack).trigger();
            }
        }
    }
}