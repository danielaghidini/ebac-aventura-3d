using System.Collections;
using UnityEngine;
using DG.Tweening;

namespace Items
{
    // Objeto que quebra com os tiros e solta moedas no chao
    public class DestructibleItemBase : MonoBehaviour
    {
        public HealthBase healthBase;
        public GameObject graphicItem;
        public Collider itemCollider;

        [Header("Shake")]
        public float shakeDuration = 0.1f;
        public int shakeForce = 1;

        [Header("Drop")]
        public int dropCoinsAmount = 5;
        public GameObject coinPrefab;
        public Transform dropPosition;
        public Vector2 randomRange = new Vector2(-1.5f, 1.5f);

        private void OnValidate()
        {
            if (healthBase == null) healthBase = GetComponent<HealthBase>();
        }

        private void Awake()
        {
            OnValidate();
            healthBase.OnDamage += OnDamage;
            healthBase.OnKill += OnKill;
        }

        // Levou tiro: balanca
        private void OnDamage(HealthBase h)
        {
            transform.DOShakeScale(shakeDuration, Vector3.up / 2, shakeForce);
        }

        // Quebrou: some e solta as moedas
        private void OnKill(HealthBase h)
        {
            graphicItem.SetActive(false);
            itemCollider.enabled = false;
            StartCoroutine(DropGroupOfCoins());
        }

        // Solta uma moeda de cada vez
        private IEnumerator DropGroupOfCoins()
        {
            for (int i = 0; i < dropCoinsAmount; i++)
            {
                DropCoins();
                yield return new WaitForSeconds(0.1f);
            }
        }

        private void DropCoins()
        {
            var i = Instantiate(coinPrefab);
            i.transform.position = dropPosition.position
                + Vector3.forward * Random.Range(randomRange.x, randomRange.y)
                + Vector3.right * Random.Range(randomRange.x, randomRange.y);
            i.transform.DOScale(0, 0.3f).SetEase(Ease.OutBack).From();
        }
    }
}
