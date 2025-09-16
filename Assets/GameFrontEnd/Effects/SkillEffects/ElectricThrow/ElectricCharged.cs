using System;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using UnityEngine;
using EventArgs = GameBackend.EventArgs;

namespace GameFrontEnd.Effects.SkillEffects.ElectricThrow
{
    public class ElectricCharged: MonoBehaviour, IEntityEventListener
    {
        public Entity player;
        private Entity target;
        public GameObject electric;

        private float timer=0;
        private int stack = 3;
        
        private List<AtkTags> lightningTags = new List<AtkTags>() { AtkTags.lightningAttack, AtkTags.normalSkill };
        private float[] elementStack = new float[Tag.elementTypeCount];

        private void Start()
        {
            elementStack[(int)ElementType.lightning] = 0.4f;
        }

        public void eventActive<T>(T eventArgs) where T : EventArgs
        {
            if (eventArgs is DmgTakeEvent e)
            {
                if(e.atkTags.Contains(AtkTags.normalSkill) || e.atkTags.Contains(AtkTags.elementharmony)) return;
                stack -= 1;
                attack();
                if (stack <= 0)
                {
                    removeSelf();
                    Destroy(gameObject, 1);
                }
            }
        }

        public void registrarTarget(Entity target, object args = null)
        {
            if (this.target != null)
            {
                removeSelf();
            }
            
            this.target = target;
            target.addListener(this);
        }

        public void removeSelf()
        {
            target.removeListener(this);
        }

        public void update(float deltaTime, Entity entity)
        {
            timer += deltaTime;
            if (timer >= 5)
            {
                attack();
                removeSelf();
                Destroy(gameObject);
            }
        }

        private void attack()
        {
            Destroy(Instantiate(electric, target.transform).gameObject, 1);
            var stat = player.status; 
            int dmg = stat.calculateTrueDamage(lightningTags, atkCoef: (float)(stat.elementMastery + 200) / 4);
            new DmgGiveEvent(dmg, Vector3.zero, player, target, lightningTags, elementStack).trigger();
        }
    }
}