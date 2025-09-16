using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameBackend.ElementHarmonyTypes.TestMagicBullet;
using GameBackend.Events;
using GameBackend.Status;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace GameBackend
{
    public abstract class Entity : MonoBehaviour
    {
        protected readonly InvokeManager invokeManager = new();

        private float _speed = 1;
        protected float[] elementsStack = new float[Tag.elementTypeCount];

        public float speed
        {
            get => _speed;
            set
            {
                _speed = value;
                if (this.animator)
                    animator.speed = _speed * TimeManager.timeRate;
            }
        }

        public bool dead { get; set; } = false;
        private bool rightBefore = false;

        protected virtual Status.Status defOfStatus => new PlayerStatus(1, 0, 0);

        public Status.Status statusData;

        public virtual PlayerStatus status
        {
            get
            {
                if (statusData is PlayerStatus data)
                {
                    var copy = new PlayerStatus(data);
                    foreach (var buffs in buffStatus)
                    {
                        buffs.buffStatus(copy);
                    }

                    return copy;
                }
                return null;
            }
            protected set { statusData = value; }
        }

        public List<IEntityEventListener> eventListener { get; set; } = new();
        public List<IBuffStatus> buffStatus { get; set; } = new();

        public Animator animator { get; set; }

        protected virtual void Awake()
        {
            this.statusData = this.defOfStatus;
            animator = GetComponent<Animator>();
            TimeManager.registrarEntity(this);
            this.elementsStack = new float[Tag.elementTypeCount];
        }

        protected virtual void Start()
        {
            statusData.entity = this;
        }

        public void addListener(IEntityEventListener listener)
        {
            this.eventListener.Add(listener);
        }

        public void addBuff(IBuffStatus buffStatus)
        {
            this.buffStatus.Add(buffStatus);
        }

        public void removeListener(IEntityEventListener listener)
        {
            this.eventListener.Remove(listener);
        }

        public void removeBuff(IBuffStatus buffStatus)
        {
            this.buffStatus.Remove(buffStatus);
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
        }

        protected virtual void OnTriggerStay2D(Collider2D other)
        {
        }

        protected virtual void OnTriggerExit2D(Collider2D other)
        {
        }

        protected virtual void OnCollisionEnter2D(Collision2D collision)
        {
        }

        public virtual void eventActive(EventArgs e)
        {
            foreach (var listener in eventListener.ToList())
            {
                listener.eventActive(e);
            }
        }

        protected virtual void update(float deltaTime)
        {
            invokeManager.update(deltaTime);
            this.eventListener.ToList().ForEach(listener => listener.update(deltaTime, this));
        }

        protected void destroy()
        {
            TimeManager.removerEntity(this);
            Destroy(this.gameObject);
        }

        public virtual void Update()
        {
            if (dead)
            {
                {
                    if (this.animator.GetCurrentAnimatorStateInfo(0).IsName("dead") &&
                        this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f)
                    {
                        destroy();
                    }
                }
                if (!rightBefore) return;
                else rightBefore = false;
            }

            update(TimeManager.deltaTime * speed);
        }

        public virtual bool dmgtake(DmgGiveEvent dmg)
        {
            if (dmg.target != this)
            {
                Debug.Log("error: target doesn't match");
                return false;
            }

            var stat = this.status;
            int realDmg = 0;
            if(stat!=null)
                realDmg = stat.calculateTakeDamage(dmg.trueDmg, dmg.atkTags);

            // Debug.Log("this.elementsStack: [" +
            //           string.Join(", ", this.elementsStack.Select(v => v.ToString()).ToArray())
            //           + "]");
            //
            // Debug.Log("dmg.elementsStack: [" +
            //           string.Join(", ", dmg.elementsStack.Select(v => v.ToString()).ToArray())
            //           + "]");

            var dmgTake = new DmgTakeEvent(realDmg, dmg.attacker, dmg.target, dmg.atkTags);

            int idx = -1;
            for (int i = 0; i < Tag.elementTypeCount; i++)
            {
                elementsStack[i] += dmg.elementsStack[i];
                if (elementsStack[i] >= 1)
                {
                    if (idx < 0)
                    {
                        idx = i;
                        elementsStack[i] = 1;
                    }
                    else
                    {
                        int tmp1 = i, tmp2 = idx;
                        elementsStack[i] = 0;
                        elementsStack[idx] = 0;
                        idx = -1;
                        var harmony = Tag.element2Harmony((ElementType)tmp1, (ElementType)tmp2);
                        if (harmony) harmony.trigger(dmg.attacker, this, dmg, dmgTake);
                    }
                }
            }

            for (int i = 0; i < Tag.elementTypeCount; i++)
            {
                if (elementsStack[i] > 1) elementsStack[i] = 1;
                else if (elementsStack[i] < 0) elementsStack[i] = 0;
            }

            bool flag = statusData.dmgTake(dmgTake.realDmg);
            dmgTake.trigger();
            return flag;
        }

        public virtual bool stagger(float deltaTime)
        {
            return true;
        }

        public virtual bool knockback(float deltaTime)
        {
            return true;
        }


        public virtual void die()
        {
            if (dead) return;
            this.dead = true;
            this.rightBefore = true;
            this.animator.SetTrigger("dead");
        }
    }

    public class EmptyEntity : Entity
    {
        public static EmptyEntity Instance { get; private set; }

        protected override void update(float deltaTime)
        {
            base.update(deltaTime);
        }

        public void Awake()
        {
            if (Instance == null)
            {
                Instance = this; // Singleton 초기화
            }
            else
            {
                Destroy(gameObject); // 중복된 매니저 제거
            }
        }
    }
}