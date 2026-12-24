using UnityEngine;
using DG.Tweening;
using Animation;

namespace Enemy
{
    // Base dos inimigos: tem vida, leva dano e morre
    public class EnemyBase : MonoBehaviour, IDamageable
    {
        public Collider enemyCollider;
        public FlashColor flashColor;
        public ParticleSystem enemyParticle;
        public float startLife = 10f;
        public float timeToDestroy = 2f;

        [SerializeField] private float _currentLife;

        [Header("Animation")]
        [SerializeField] private AnimationBase _animationBase;

        [Header("Start Animation")]
        public float startAnimationDuration = 0.2f;
        public Ease startAnimationEase = Ease.OutBack;
        public bool startWithBornAnimation = true;

        private void Awake()
        {
            Init();
        }

        protected virtual void Init()
        {
            ResetLife();
            if (startWithBornAnimation) BornAnimation();
        }

        protected void ResetLife()
        {
            _currentLife = startLife;
        }

        // Chamado pelo tiro
        public void Damage(float damage)
        {
            OnDamage(damage);
        }

        public void OnDamage(float damage)
        {
            if (flashColor != null) flashColor.Flash();
            if (enemyParticle != null) enemyParticle.Emit(15);

            _currentLife -= damage;
            if (_currentLife <= 0) Kill();
        }

        protected virtual void Kill()
        {
            OnKill();
        }

        // Desliga a colisao, toca a animacao de morte e depois some
        protected virtual void OnKill()
        {
            if (enemyCollider != null) enemyCollider.enabled = false;
            PlayAnimationByTrigger(AnimationType.DEATH);
            Destroy(gameObject, timeToDestroy);
        }

        #region ANIMATION
        // O inimigo nasce crescendo do zero
        private void BornAnimation()
        {
            transform.DOScale(0, startAnimationDuration).SetEase(startAnimationEase).From();
        }

        public void PlayAnimationByTrigger(AnimationType animationType)
        {
            _animationBase.PlayAnimationByTrigger(animationType);
        }
        #endregion
    }
}
