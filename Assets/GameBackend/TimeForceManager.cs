using System;
using System.Collections.Generic;
using GameFrontEnd.Objects;
using UnityEngine;

namespace GameBackend
{
    public class TimeForceManager:MonoBehaviour
    {
        public static TimeForceManager Instance;

        public PlayerObjectMagic playerObject;

        private void Start()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private Queue<ElementHarmony> elementHarmonyQueue = new Queue<ElementHarmony>();

        private float timer = 0;
        
        private void Update()
        {
            timer -= Time.deltaTime;
            if(timer < 0) timer = 0;
        }

        public void ElementHarmonyActive(ElementHarmony harmony)
        {
            if(timer>0) return;
            elementHarmonyQueue.Enqueue(harmony);
            timer = 0.1f;
            if (elementHarmonyQueue.Count == 7)
            {
                
            }
        }
    }
}