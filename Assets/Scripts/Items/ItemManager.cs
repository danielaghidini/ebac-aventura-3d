using System.Collections.Generic;
using UnityEngine;
using Ebac.Core.Singleton;

namespace Items
{
    // Tipos de item que existem no jogo
    public enum ItemType
    {
        COIN,
        LIFE_PACK
    }

    // Inventario: sabe quantos itens de cada tipo o jogador tem
    public class ItemManager : Singleton<ItemManager>
    {
        public List<ItemSetup> itemSetups;

        private void Start()
        {
            ResetItems();
            LoadItemsFromSave();
        }

        // Todo item comeca o jogo com zero
        private void ResetItems()
        {
            foreach (var i in itemSetups)
            {
                i.soInt.value = 0;
            }
        }

        private void LoadItemsFromSave()
        {
            AddByType(ItemType.COIN, SaveManager.Instance.Setup.coins);
            AddByType(ItemType.LIFE_PACK, SaveManager.Instance.Setup.lifePacks);
        }

        public ItemSetup GetItemByType(ItemType itemType)
        {
            return itemSetups.Find(i => i.itemType == itemType);
        }

        public void AddByType(ItemType itemType, int amount = 1)
        {
            GetItemByType(itemType).soInt.value += amount;
        }

        public void RemoveByType(ItemType itemType, int amount = 1)
        {
            var item = GetItemByType(itemType);
            item.soInt.value -= amount;

            // Seguranca: nunca fica menor que zero
            if (item.soInt.value < 0) item.soInt.value = 0;
        }
    }

    // Configuracao de cada item do inventario
    [System.Serializable]
    public class ItemSetup
    {
        public ItemType itemType;
        public SOInt soInt;
        public Sprite icon;
    }
}
