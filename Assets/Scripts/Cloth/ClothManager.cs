using System.Collections.Generic;
using UnityEngine;
using Ebac.Core.Singleton;

namespace Cloth
{
    // Tipos de roupa que existem no jogo
    public enum ClothType
    {
        BASIC,
        SPEED,
        STRONG,
        NONE
    }

    // Guarda todas as roupas em um lugar so
    public class ClothManager : Singleton<ClothManager>
    {
        public List<ClothSetup> clothSetups;

        // Roupas que estao na cena
        public List<ClothItemBase> clothItems;

        public ClothSetup GetSetupByType(ClothType clothType)
        {
            return clothSetups.Find(i => i.clothType == clothType);
        }

        // Veste a roupa salva, como se o jogador tivesse pegado ela de novo
        public void LoadCloth(ClothType clothType)
        {
            if (clothType == ClothType.NONE) return;

            clothItems.Find(i => i.clothType == clothType).Collect();
        }
    }

    // Configuracao de cada roupa: o tipo e a textura
    [System.Serializable]
    public class ClothSetup
    {
        public ClothType clothType;
        public Texture2D texture;
    }
}
