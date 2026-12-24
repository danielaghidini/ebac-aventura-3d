using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Animation;
using Ebac.StateMachine;

namespace Boss
{
    public enum BossAction
    {
        INIT,
        WALK,
        ATTACK,
        DEATH
    }

    // Chefao: aparece, anda ate um ponto, ataca e repete ate morrer
    public class BossBase : MonoBehaviour
    {
        public HealthBase healthBase;
        public FlashColor flashColor;
        public Collider bossCollider;

        [Header("Animation")]
        public AnimationBase animationBase;
        public float startAnimationDuration = 0.5f;
        public Ease startAnimationEase = Ease.OutBack;

        [Header("Walk")]
        public float speed = 5f;
        public List<Transform> waypoints;

        [Header("Attack")]
        public GunBase gunBase;
        public int attackAmount = 5;
        public float timeBetweenAttacks = 0.5f;

        private StateMachine<BossAction> _stateMachine;
        private Player _player;

        private void Awake()
        {
            Init();
            healthBase.OnDamage += OnBossDamage;
            healthBase.OnKill += OnBossKill;
        }

        private void Init()
        {
            _player = FindAnyObjectByType<Player>();

            _stateMachine = new StateMachine<BossAction>();
            _stateMachine.Init();
            _stateMachine.RegisterStates(BossAction.INIT, new BossStateInit());
            _stateMachine.RegisterStates(BossAction.WALK, new BossStateWalk());
            _stateMachine.RegisterStates(BossAction.ATTACK, new BossStateAttack());
            _stateMachine.RegisterStates(BossAction.DEATH, new BossStateDeath());
        }

        public void SwitchState(BossAction state)
        {
            _stateMachine.SwitchState(state, this);
        }

        #region LIFE
        private void OnBossDamage(HealthBase h)
        {
            flashColor.Flash();
        }

        private void OnBossKill(HealthBase h)
        {
            SwitchState(BossAction.DEATH);
        }

        // Encostou no jogador: da dano nele
        private void OnCollisionEnter(Collision collision)
        {
            Player p = collision.transform.GetComponent<Player>();
            if (p != null) p.healthBase.Damage(1);
        }
        #endregion

        #region WALK
        public void GoToRandomPoint(Action onArrive = null)
        {
            StartCoroutine(GoToPointCoroutine(waypoints[UnityEngine.Random.Range(0, waypoints.Count)], onArrive));
        }

        private IEnumerator GoToPointCoroutine(Transform t, Action onArrive)
        {
            while (Vector3.Distance(transform.position, t.position) > 1f)
            {
                transform.LookAt(t.position);
                transform.position = Vector3.MoveTowards(transform.position, t.position, Time.deltaTime * speed);
                yield return null;
            }

            onArrive?.Invoke();
        }
        #endregion

        #region ATTACK
        public void StartAttack(Action endCallback = null)
        {
            StartCoroutine(StartAttackCoroutine(endCallback));
        }

        // Cada ataque: olha para o jogador, pulsa e atira
        private IEnumerator StartAttackCoroutine(Action endCallback)
        {
            int attacks = 0;

            while (attacks < attackAmount)
            {
                attacks++;
                transform.LookAt(_player.transform.position);
                transform.DOScale(1.1f, 0.1f).SetLoops(2, LoopType.Yoyo);
                gunBase.Shoot();
                yield return new WaitForSeconds(timeBetweenAttacks);
            }

            endCallback?.Invoke();
        }
        #endregion

        #region ANIMATION
        // Cresce do zero e depois comeca a andar
        public void StartInitAnimation()
        {
            transform.DOScale(0, startAnimationDuration).SetEase(startAnimationEase).From()
                .OnComplete(() => SwitchState(BossAction.WALK));
        }

        public void StartDeathAnimation()
        {
            transform.DOKill();
            bossCollider.enabled = false;
            animationBase.PlayAnimationByTrigger(AnimationType.DEATH);
        }
        #endregion
    }
}
