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
        STRONG
    }

    // Guarda todas as roupas em um lugar so
    public class ClothManager : Singleton<ClothManager>
    {
        public List<ClothSetup> clothSetups;

        public ClothSetup GetSetupByType(ClothType clothType)
        {
            return clothSetups.Find(i => i.clothType == clothType);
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
