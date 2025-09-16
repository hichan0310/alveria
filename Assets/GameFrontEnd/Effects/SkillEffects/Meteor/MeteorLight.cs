using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameFrontEnd.Effects.SkillEffects.Meteor
{
    public class MeteorLight:SkillEffect
    {
        public bool off { get; set; } = false;
        private Light2D light2D;
        private List<Entity> entities = new();
        public PlayerStatus stat { get; set; }
        private List<AtkTags> atkTags = new List<AtkTags>() { AtkTags.fireAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];
        private Collider2D collider2D;


        private void Start()
        {
            timeIgnore = true;
            elementStack[(int)ElementType.fire] = 1f;
            light2D = gameObject.GetComponent<Light2D>();
            collider2D = gameObject.GetComponent<Collider2D>();
            collider2D.enabled = false;
        }

        protected override void update(float deltaTime)
        {
            if (off)
            {
                collider2D.enabled = true;  
                light2D.pointLightOuterRadius -= deltaTime * 300;
            }
            else
            {
                light2D.pointLightOuterRadius += deltaTime * 30;
            }
        }

        protected override void OnTriggerEnter2D(Collider2D col)
        {
            var e = col.gameObject.GetComponent<Entity>();
            if(e == null) return;
            if (e == stat.entity || entities.Contains(e)) return;
            if (e)
            {
                entities.Add(e);
                var tag = atkTags.ToList();
                var dmg = stat.calculateTrueDamage(tag, atkCoef: 1000);
                new DmgGiveEvent(dmg, Vector3.zero, stat.entity, e, tag, elementStack).trigger();
            }
        }
    }
}