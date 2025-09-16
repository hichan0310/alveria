using UnityEngine;
using GameBackend;

namespace GameFrontEnd.Objects.BossFightElaria
{
    public class Ria : Entity
    {
        public Elaria elaria;
        public PlayerObjectMagic playerObject;
        public Ball ball;

        public float orbitRadius = 2f;
        public float orbitSpeed = 1f;
        private float angle = 0f;

        public float summonInterval = 3f;
        private float summonTimer = 0f;

        private void Update()
        {
            // 플레이어 기준 원형 회전
            angle += orbitSpeed * Time.deltaTime;
            float x = Mathf.Cos(angle) * orbitRadius;
            float y = Mathf.Sin(angle) * orbitRadius;

            transform.position = playerObject.transform.position + new Vector3(x, y, 0f);

            // 일정 시간마다 summonBall 호출
            summonTimer += Time.deltaTime;
            if (summonTimer >= summonInterval)
            {
                summonTimer = 0f;
                summonBall();
            }
        }

        public void summonBall()
        {
            var b = Instantiate(ball);
            b.transform.position = transform.position;
            b.elaria = elaria;
        }
    }
}