using System.Collections.Generic;
using UnityEngine;

namespace Cloth
{
    // Troca a textura do personagem, que e a roupa dele
    public class ClothChanger : MonoBehaviour
    {
        // Partes do corpo que mudam de cor
        public List<SkinnedMeshRenderer> meshes;

        // Nome da textura dentro do shader do material
        public string shaderIdName = "_BaseMap";

        private Texture2D _defaultTexture;

        // Guarda a roupa normal para poder voltar depois
        private void Awake()
        {
            _defaultTexture = (Texture2D)meshes[0].material.GetTexture(shaderIdName);
        }

        public void ChangeTexture(ClothSetup setup)
        {
            meshes.ForEach(i => i.material.SetTexture(shaderIdName, setup.texture));
        }

        public void ResetTexture()
        {
            meshes.ForEach(i => i.material.SetTexture(shaderIdName, _defaultTexture));
        }
    }
}
