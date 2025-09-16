using UnityEngine;

namespace GameBackend.ElementHarmonyTypes.TestMagicBullet
{
    public class Balsa:MonoBehaviour
    {
        public TestMagicBullet magicBullet;
        public GameObject target;
        
        private void OnMouseDown()
        {
            var tmp=Instantiate(magicBullet);
            tmp.transform.position = transform.position;
            tmp.target=target;
        }
    }
}