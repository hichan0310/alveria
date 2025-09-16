using GameBackend;
using GameBackend.Events;
using UnityEngine;

namespace GameFrontEnd.Objects.MapObjects
{
    public class Torch:MapObject
    {
        public bool fireOn { get; set; } = true;
        public GameObject fireEffect;
        //public ParticleSystem.EmissionModule fireEffectPSEmission;
        //public ParticleSystem.MainModule fireEffectPSMainModule;

        protected override void Awake()
        {
            base.Awake();
            //fireEffectPSEmission = fireEffect.GetComponent<ParticleSystem.EmissionModule>();
//            fireEffectPSMainModule = fireEffect.GetComponent<ParticleSystem.MainModule>();
        }

        public override void eventActive(EventArgs e)
        {
            if (e is ElementHarmonyActive elementHarmonyActive)
            {
                Debug.Log(elementHarmonyActive);
                fireOn = false;
            }
        }

        public override bool dmgtake(DmgGiveEvent dmg)
        {
            if (dmg.atkTags.Contains(AtkTags.fireAttack))
            {
                //Debug.Log(dmg);
                fireOn = true;
                elementsStack[(int)ElementType.fire]=1;
            }

            var res = base.dmgtake(dmg);
            return res;
        }

        protected override void update(float deltaTime)
        {
            //Debug.Log("fuck");
            base.update(deltaTime);
            //fireEffectPSMainModule.simulationSpeed = TimeManager.timeRate; 
            //fireEffectPSEmission.enabled = fireOn;
            if(fireOn) elementsStack[(int)ElementType.fire]=1;
        }
    }
}