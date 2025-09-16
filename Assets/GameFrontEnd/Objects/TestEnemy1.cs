using System.Collections.Generic;
using GameBackend;
using GameBackend.Events;
using GameBackend.Status;
using GameFrontEnd.Effects;
using UnityEngine;

namespace GameFrontEnd.Objects
{
    public class TestEnemy1:Enemy
    {
        private List<AtkTags> atkTags = new() { AtkTags.normalAttack, AtkTags.physicalAttack };
        public HpBar hpBar;


        private void Start()
        {
            base.Start();
            GameObject.FindGameObjectsWithTag("Player");
            hpBar=Instantiate(hpBar, transform, true);
            hpBar.transform.localPosition = new Vector3(0, 0.5f, 0.1f);
            this.status = new PlayerStatus(30000, 100, 100);
        }

        protected override void update(float deltaTime)
        {
            base.update(deltaTime);
            if (this.dead)
            {
                // EntityDieEvent evnt = new EntityDieEvent(this, );
                // evnt.trigger();
                Destroy(hpBar);
            }
            else
            {
                hpBar.ratio=(float)status.nowHp/status.maxHp;
                hpBar.transform.localScale = new Vector3(transform.localScale.x, 1, 1);
            }
        }

        protected override void OnTriggerStay2D(Collider2D other)
        {
            if(other is PolygonCollider2D && other.gameObject.tag == "Player" && isAttack == true)
            {
                isAttack = false;
                PlayerObjectMagic player = other.GetComponent<PlayerObjectMagic>();
                invokeManager.invoke(normalAttackDamage, new List<object> {player}, 0.2f);
            }
        }

        private void normalAttackDamage(List<object> players)
        {
            foreach (PlayerObjectMagic player in players)
            {
                new DmgGiveEvent(
                    this.status.calculateTrueDamage(atkTags, atkCoef: 100),
                    Vector3.zero, this, player, atkTags
                ).trigger();
            }
        }
    }
}