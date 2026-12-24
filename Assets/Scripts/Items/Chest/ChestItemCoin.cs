using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace Items
{
    // Moedas que saem do bau
    public class ChestItemCoin : ChestItemBase
    {
        public int coinNumber = 10;
        public GameObject coinObject;
        public Vector2 randomRange = new Vector2(-0.5f, 0.5f);
        public float tweenEndTime = 0.5f;

        private List<GameObject> _items = new List<GameObject>();

        public override void ShowItem()
        {
            CreateItems();
        }

        // Cria as moedas espalhadas, crescendo do zero
        private void CreateItems()
        {
            for (int i = 0; i < coinNumber; i++)
            {
                var item = Instantiate(coinObject);
                item.transform.position = transform.position
                    + Vector3.forward * Random.Range(randomRange.x, randomRange.y)
                    + Vector3.right * Random.Range(randomRange.x, randomRange.y);
                item.transform.DOScale(0, 0.2f).SetEase(Ease.OutBack).From();
                _items.Add(item);
            }
        }

        // As moedas sobem, somem e entram no inventario
        public override void Collect()
        {
            SFXPool.Instance.Play(SFXType.COIN);

            foreach (var i in _items)
            {
                i.transform.DOMoveY(2f, tweenEndTime).SetRelative();
                i.transform.DOScale(0, tweenEndTime / 2).SetDelay(tweenEndTime / 2);
                ItemManager.Instance.AddByType(ItemType.COIN);
            }
        }
    }
}
