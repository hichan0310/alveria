using System;
using System.Collections;
using System.Collections.Generic;
using GameBackend;
using GameBackend.Skills.NormalSkill;
using GameBackend.Skills.SpecialSkill;
using GameBackend.Status;
using GameFrontEnd.Effects;
using UnityEngine;

namespace GameFrontEnd.Objects
{
    public enum Direction
    {
        right,
        left
    }

    public class PlayerControlInfo
    {
        public bool controlable { get; set; } = true;
        public bool moveable { get; set; } = true;
        public bool jumpable { get; set; } = true;
        public bool attackable { get; set; } = true;
        public bool normalSkillExecutable { get; set; } = true;
        public bool specialSkillExecutable { get; set; } = true;
        public bool dashable { get; set; } = true;
        private bool doubleJump { get; set; } = false;
    }

    public class PlayerObjectMagic : Player<TestPlayerInfo1>
    {
        public AimSupport support;

        private List<AtkTags> atkTags = new() { AtkTags.normalAttack, AtkTags.physicalAttack };
        private Dictionary<string, int> normalAttackDamage;
        private List<Collider2D> collidersInside = new();
        private int dmg;
        public HpBar hpBar;
        public Rigidbody2D rb { get; private set; }
        private bool _stopMoving = false;

        public bool stopMoving
        {
            set
            {
                if (value)
                {
                    rb.gravityScale = 0;
                }
                else
                {
                    rb.gravityScale = 1;
                }
                _stopMoving = value;
            }
        }


        public Direction direction { get; set; } = Direction.right;

        public NormalSkill normalSkill;
        public NormalSkill specialSkill;
        public List<Artifact> artifects;

        public Wand wand;

        public PlayerControlInfo controlInfo = new PlayerControlInfo();

        public float dashSpeed = 15f;
        public float dashDuration = 0.2f;
        private bool isDashing = false;
        private float dashTime = 0f;
        private Collider2D hitbox;

        private float movePowerCoef = 1;
        private Coroutine attackCoroutine = null;
        private bool isAttacking = false;
        private bool inputBuffered = false;

        private void Start()
        {
            this.status = new PlayerStatus(10000, 1000, 100);
            base.Start();
            this.hitbox = GetComponent<Collider2D>();
            this.rb = this.GetComponent<Rigidbody2D>();

            this.normalSkill = Instantiate(this.normalSkill);
            this.specialSkill = Instantiate(this.specialSkill);

            hpBar = Instantiate(hpBar, transform, true);
            hpBar.transform.localPosition = new Vector3(0, 0.8f, 0);

            normalSkill.registrarTarget(this);
            specialSkill.registrarTarget(this);

            foreach (var artifect in artifects)
            {
                artifect.registrarTarget(this);
            }

            changeWand(this.wand);
        }

        public void changeWand(Wand wand)
        {
            this.wand = Instantiate(wand, transform);
            this.wand.registrarTarget(this);
        }

        public void addArtifact(Artifact artifact)
        {
            this.artifects.Add(artifact);
            artifact.registrarTarget(this);
        }

        protected override void update(float deltaTime)
        {
            base.update(deltaTime);
            if (support.target.x > this.transform.position.x) this.direction = Direction.right;
            else this.direction = Direction.left;

            if (_stopMoving)
            {
                rb.linearVelocity = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
            }

            if (!controlInfo.controlable) return;

            // 공격 입력 처리
            if (!isAttacking && controlInfo.attackable && Input.GetMouseButtonDown(0))
            {
                attackCoroutine = StartCoroutine(PerformNormalAttack(support.target));
            }
            else if (isAttacking && Input.GetMouseButtonDown(0))
            {
                inputBuffered = true;
            }

            hpBar.ratio = (float)status.nowHp / status.maxHp;

            if (controlInfo.moveable)
            {
                if (Input.GetKey(KeyCode.A))
                {
                    rb.AddForce(Vector3.left * 10);
                }
                else if (Input.GetKey(KeyCode.D))
                {
                    rb.AddForce(Vector3.right * 10);
                }

                Vector2 v = rb.linearVelocity;
                float moveLimit = status.movePower * movePowerCoef;
                if (Mathf.Abs(v.x) > moveLimit)
                {
                    v.x = Mathf.Sign(v.x) * moveLimit;
                    rb.linearVelocity = v;
                }

                if (controlInfo.jumpable && Input.GetKeyDown(KeyCode.Space))
                {
                    rb.linearVelocityY = 5;
                }
            }


            if (controlInfo.normalSkillExecutable && Input.GetKeyDown(KeyCode.E))
            {
                normalSkill.execute();
            }
            if (controlInfo.normalSkillExecutable && Input.GetKeyDown(KeyCode.Q))
            {
                specialSkill.execute();
            }


            // Dash Trigger
            if (controlInfo.dashable)
            {
                if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing)
                {
                    isDashing = true;
                    dashTime = dashDuration;
                    hitbox.enabled = false;
                    controlInfo.attackable = false;
                    rb.gravityScale = 0;

                    if (attackCoroutine != null)
                    {
                        StopCoroutine(attackCoroutine);
                        setMovePowerMultiplier(1f);
                        isAttacking = false;
                        inputBuffered = false;
                    }
                }
            }

            // Dash Update
            if (isDashing)
            {
                float dashDirection;
                var A = Input.GetKey(KeyCode.A);
                var D = Input.GetKey(KeyCode.D);
                if (A && !D)
                {
                    dashDirection = -1;
                }
                else if (D && !A)
                {
                    dashDirection = 1;
                }
                else
                {
                    dashDirection = (direction == Direction.right) ? 1f : -1f;
                }

                rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0);
                dashTime -= deltaTime;

                if (dashTime <= 0f)
                {
                    isDashing = false;
                    hitbox.enabled = true;
                    controlInfo.attackable = true;
                    rb.gravityScale = 1;
                }
            }
        }

        private void setMovePowerMultiplier(float multiplier)
        {
            this.movePowerCoef = multiplier;
        }

        private IEnumerator PerformNormalAttack(Vector3 target)
        {
            isAttacking = true;
            inputBuffered = false;
            setMovePowerMultiplier(0.3f);

            float elapsed = 0f;
            while (elapsed < wand.beforeDelay)
            {
                if (isDashing) goto ExitEarly;
                elapsed += Time.deltaTime;
                yield return null;
            }

            wand.normalAttack(target);

            elapsed = 0f;
            while (elapsed < wand.afterDelay)
            {
                if (isDashing) goto ExitEarly;
                yield return null;
                elapsed += Time.deltaTime;
            }

            setMovePowerMultiplier(1f);
            isAttacking = false;

            if (inputBuffered)
            {
                attackCoroutine = StartCoroutine(PerformBufferedAttack());
            }

            yield break;

            ExitEarly:
            setMovePowerMultiplier(1f);
            isAttacking = false;
            yield break;
        }

        private IEnumerator PerformBufferedAttack()
        {
            isAttacking = true;
            inputBuffered = false;
            setMovePowerMultiplier(0.3f);

            wand.normalAttack(support.target);

            float elapsed = 0f;
            while (elapsed < wand.afterDelay)
            {
                if (isDashing) goto ExitEarly;
                yield return null;
                elapsed += Time.deltaTime;
            }

            setMovePowerMultiplier(1f);
            isAttacking = false;

            if (inputBuffered)
            {
                attackCoroutine = StartCoroutine(PerformBufferedAttack());
            }

            yield break;

            ExitEarly:
            setMovePowerMultiplier(1f);
            isAttacking = false;
            yield break;
        }
    }
}