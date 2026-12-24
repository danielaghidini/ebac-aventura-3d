using UnityEngine;

namespace Items
{
    // Item que o jogador pega ao encostar: moeda, kit de vida ou outro
    public class ItemCollectableBase : MonoBehaviour
    {
        public ItemType itemType;
        public string compareTag = "Player";
        public GameObject graphicItem;
        public Collider itemCollider;
        public SFXType sfxType;

        private void OnTriggerEnter(Collider other)
        {
            if (other.transform.CompareTag(compareTag))
            {
                Collect();
            }
        }

        protected virtual void Collect()
        {
            // Desliga o collider para nao contar o mesmo item duas vezes
            if (itemCollider != null) itemCollider.enabled = false;
            if (graphicItem != null) graphicItem.SetActive(false);

            OnCollect();
            SFXPool.Instance.Play(sfxType);

            // Tira o objeto da cena, senao a moeda com fisica atrapalha o caminho
            Destroy(gameObject);
        }

        // Coloca o item no inventario
        protected virtual void OnCollect()
        {
            ItemManager.Instance.AddByType(itemType);
        }
    }
}
