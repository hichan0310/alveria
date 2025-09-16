using System.Collections;
using GameBackend.Events;
using GameFrontEnd.Effects.ElementHarmonyEffects;
using UnityEngine;

namespace GameBackend.ElementHarmonyTypes
{
    public class AbyssFire : ElementHarmony
    {
        public override string name => "AbyssFire";
        public LightGidung FireGidung;
        public GameObject Impact;
        
        public static AbyssFire instance;
        
        private void Start()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(gameObject);
        }

        public override void trigger(Entity player, Entity target, DmgGiveEvent giveEvent, DmgTakeEvent takeEvent)
        {
            base.trigger(player, target, giveEvent, takeEvent);
            var gidung = Instantiate(FireGidung, target.transform);
            new Corrosion(5).registrarTarget(player);
            
            gidung.attacker = player;
            LineRenderer lineRenderer = gidung.GetComponent<LineRenderer>();
            lineRenderer.startWidth = 2f;
            lineRenderer.endWidth = 2f;

            Vector3 top = target.transform.position + Vector3.up * 40f;
            Vector3 bottom = target.transform.position;

            // 초기 상태: 위에서 아래로 그어질 선
            lineRenderer.SetPosition(0, top);
            lineRenderer.SetPosition(1, top);

            // 불기둥 연출 코루틴 시작
            gidung.GetComponent<MonoBehaviour>().StartCoroutine(AnimateBeam(lineRenderer, top, bottom, 0.1f));
        }

        private IEnumerator AnimateBeam(LineRenderer lr, Vector3 start, Vector3 end, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector3 current = Vector3.Lerp(start, end, t);
                lr.SetPosition(0, current);  // 내려오는 끝점
                yield return null;
            }

            lr.SetPosition(0, end);  // 정확히 도달하게 마무리

            // 충격 효과 생성
            if (Impact != null)
            {
                GameObject impact = Instantiate(Impact, end, Quaternion.identity);
                Destroy(impact, 1f);
            }

            // 일정 시간 후 불기둥 제거
            Destroy(lr.gameObject, 3f);
        }
    }
}