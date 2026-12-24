using UnityEngine;
using DG.Tweening;

namespace Items
{
    // Bau: mostra um aviso quando o jogador chega perto e abre com a tecla Z
    public class ChestBase : MonoBehaviour
    {
        public KeyCode keyCode = KeyCode.Z;
        public Animator animator;
        public string triggerOpen = "Open";

        [Header("Notification")]
        public GameObject notification;
        public float tweenDuration = 0.2f;
        public Ease tweenEase = Ease.OutBack;

        [Space]
        public ChestItemBase chestItem;

        private float _startScale;
        private bool _chestOpened = false;

        private void Start()
        {
            _startScale = notification.transform.localScale.x;
            HideNotification();
        }

        private void Update()
        {
            // So abre se o jogador estiver perto (com o aviso ligado)
            if (Input.GetKeyDown(keyCode) && notification.activeSelf)
            {
                OpenChest();
            }
        }

        private void OpenChest()
        {
            // Nao deixa abrir duas vezes
            if (_chestOpened) return;

            animator.SetTrigger(triggerOpen);
            _chestOpened = true;
            HideNotification();

            // Espera a tampa abrir para mostrar as moedas
            Invoke(nameof(ShowItem), 1f);
        }

        private void ShowItem()
        {
            chestItem.ShowItem();
            Invoke(nameof(CollectItem), 1f);
        }

        private void CollectItem()
        {
            chestItem.Collect();
        }

        private void OnTriggerEnter(Collider other)
        {
            Player p = other.transform.GetComponent<Player>();
            if (p != null && !_chestOpened) ShowNotification();
        }

        private void OnTriggerExit(Collider other)
        {
            Player p = other.transform.GetComponent<Player>();
            if (p != null) HideNotification();
        }

        private void ShowNotification()
        {
            notification.SetActive(true);
            notification.transform.localScale = Vector3.zero;
            notification.transform.DOScale(_startScale, tweenDuration).SetEase(tweenEase);
        }

        private void HideNotification()
        {
            notification.SetActive(false);
        }
    }
}
