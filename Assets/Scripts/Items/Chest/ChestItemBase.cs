using UnityEngine;

namespace Items
{
    // Base do que vem dentro do bau
    public class ChestItemBase : MonoBehaviour
    {
        // Mostra os itens
        public virtual void ShowItem()
        {
        }

        // Entrega os itens para o jogador
        public virtual void Collect()
        {
        }
    }
}
