using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameBackend
{
    public abstract class SkillEffect : MonoBehaviour
    {
        protected readonly InvokeManager invokeManager = new();
        protected float timer = 0;
        protected Animator animator;
        protected SpriteRenderer spriteRenderer;
        protected bool timeIgnore = false;


        private void Awake()
        {
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        protected abstract void update(float deltaTime);

        public virtual void Update()
        {
            if (timeIgnore) update(Time.deltaTime);
            else update(TimeManager.deltaTime);
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            //Debug.Log($"{gameObject.tag}와 {other.tag} 충돌");
        }

        protected void destroy()
        {
            Destroy(gameObject);
        }

        protected void setAlpha(float alpha)
        {
            Color color = spriteRenderer.color;
            color.a = Mathf.Clamp01(alpha);
            spriteRenderer.color = color;
        }

        protected void checkAlpha(float start, float end, float startAlpha, float endAlpha)
        {
            if (start <= timer && timer < end)
            {
                setAlpha(Mathf.Lerp(startAlpha, endAlpha, (timer - start) / (end - start)));
            }
        }

        protected void checkMove(float start, float end, Vector3 startPos, Vector3 endPos)
        {
            if (start <= timer && timer < end)
            {
                Vector3 pos = Vector3.Lerp(startPos, endPos, (timer - start) / (end - start));
                this.transform.localPosition = pos;
            }
        }

        protected void checkScale(float start, float end, Vector3 startScale, Vector3 endScale)
        {
            if (start <= timer && timer < end)
            {
                Vector3 pos = Vector3.Lerp(startScale, endScale, (timer - start) / (end - start));
                this.transform.localScale = pos;
            }
        }

        protected void checkDestroy(float time)
        {
            if (time <= timer)
            {
                destroy();
            }
        }

        // public static List<Collider2D> getTouchedColliders(Collider2D col)
        // {
        //     var results = new List<Collider2D>();
        //     Debug.Log(col.transform.position);
        //     col.Overlap(new ContactFilter2D().NoFilter(), results);
        //     results.Remove(col);
        //     return results;
        // }

        // protected List<Collider2D> getTouchedColliders(Collider2D hitCollider)
        // {
        //     // hitCollider의 bounds (경계 박스)를 사용하여 오버랩 체크
        //     // Physics2D.OverlapAreaAll은 주어진 두 점(min, max)으로 정의되는 사각형 영역 내의 모든 콜라이더를 반환합니다.
        //     // hitCollider.bounds.min은 경계 박스의 좌하단 코너, hitCollider.bounds.max는 우상단 코너입니다.

        //     Vector2 minBounds = hitCollider.bounds.min;
        //     Vector2 maxBounds = hitCollider.bounds.max;

        //     return Physics2D.OverlapAreaAll(minBounds, maxBounds)
        //         .Where(col => col != hitCollider) // 자기 자신 제외
        //         .ToList();
        // }
        
        protected List<Collider2D> getTouchedColliders(Collider2D col)
        {
            if (col is CircleCollider2D circle)
                return Physics2D.OverlapCircleAll(new Vector3(col.gameObject.transform.position.x, col.gameObject.transform.position.y, -1f), circle.radius * circle.transform.lossyScale.x, Physics2D.AllLayers).ToList();
            if (col is BoxCollider2D box)
                return Physics2D.OverlapBoxAll(new Vector3(col.gameObject.transform.position.x, col.gameObject.transform.position.y, -1f), box.size, box.transform.eulerAngles.z).ToList();
            return new List<Collider2D>();
        }
    }
}