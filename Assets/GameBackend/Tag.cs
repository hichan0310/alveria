using System;
using System.Collections.Generic;
using System.Linq;
using GameBackend.ElementHarmonyTypes;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend
{
    public enum ElementType
    {
        fire = 0,
        water = 1,
        wind = 2,
        lightning = 3,
        shadow = 4,
        ice = 5,
    }

    public enum AtkTags
    {
        All = 0,
        normalAttack = 1,
        normalSkill = 2,
        specialSkill = 3,
        jumpAttack = 4,
        physicalAttack = 5,
        fireAttack = 6,
        waterAttack = 7,
        windAttack = 8,
        lightningAttack = 9,
        shadowAttack = 10,
        iceAttack = 11,
        statusEffect = 12,
        selfHit = 13,
        bloodLossDamage = 14,
        artifactDamage = 15,
        projectileDamage = 16,
        notcriticalHit = 17,
        elementharmony = 18,
        poisonDamage = 19,
        freezeDamage = 20,
        notTakeEvent = 21,
        pullingMobs = 22,
        criticalHit = 23,
    }

    public static class Tag
    {
        public static ElementHarmony element2Harmony(ElementType elementType1, ElementType elementType2)
        {
            if (elementType1 == ElementType.fire)
            {
                if(elementType2 == ElementType.ice) return ThermalShock.instance;
                if(elementType2 == ElementType.wind) return BlazingCyclone.instance;
                if(elementType2 == ElementType.shadow) return AbyssFire.instance;
                if(elementType2 == ElementType.water) return ScaldingZone.instance;
                if(elementType2 == ElementType.lightning) return OverLoad.instance;
            }
            else if (elementType1 == ElementType.ice)
            {
                if(elementType2 == ElementType.fire) return ThermalShock.instance;
                if(elementType2 == ElementType.water) return Freeze.instance;
                if(elementType2 == ElementType.wind) return Blizard.instance;
                if(elementType2 == ElementType.shadow) return FrostShade.instance;
                if(elementType2 == ElementType.lightning) return SuperConduct.instance;
            }
            else if (elementType1 == ElementType.wind)
            {
                if(elementType2 == ElementType.fire) return BlazingCyclone.instance;
                if(elementType2 == ElementType.ice) return Blizard.instance;
                if(elementType2 == ElementType.water) return WaterCyclone.instance;
                if(elementType2 == ElementType.lightning) return StormInterference.instance;
                if(elementType2 == ElementType.shadow) return AbyssSpreading.instance;
            }
            else if (elementType1 == ElementType.water)
            {
                if(elementType2 == ElementType.ice) return Freeze.instance;
                if(elementType2 == ElementType.lightning) return Electrocute.instance;
                if(elementType2 == ElementType.shadow) return Poisoning.instance;
                if(elementType2 == ElementType.fire) return ScaldingZone.instance;
                if(elementType2 == ElementType.wind) return WaterCyclone.instance;
            }
            else if (elementType1 == ElementType.lightning)
            {
                if(elementType2 == ElementType.water) return Electrocute.instance;
                if(elementType2 == ElementType.shadow) return AbyssBolt.instance;
                if(elementType2 == ElementType.fire) return OverLoad.instance;
                if(elementType2 == ElementType.wind) return StormInterference.instance;
                if(elementType2 == ElementType.ice) return SuperConduct.instance;
            }
            else if (elementType1 == ElementType.shadow)
            {
                if(elementType2 == ElementType.fire) return AbyssFire.instance;
                if(elementType2 == ElementType.lightning) return AbyssBolt.instance;
                if(elementType2 == ElementType.water) return Poisoning.instance;
                if(elementType2 == ElementType.ice) return FrostShade.instance;
                if (elementType2 == ElementType.wind) return AbyssSpreading.instance;
            }
            return null;
        }
        public static int elementTypeCount = Enum.GetValues(typeof(ElementType)).Length;
        public static int atkTagCount = Enum.GetValues(typeof(AtkTags)).Length;
    }
}