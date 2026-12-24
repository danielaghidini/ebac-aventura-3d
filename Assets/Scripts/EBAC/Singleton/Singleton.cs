using UnityEngine;

namespace Ebac.Core.Singleton
{
    // Garante que so existe um objeto deste tipo e deixa ele facil de acessar
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance;

        protected virtual void Awake()
        {
            if (Instance == null)
                Instance = GetComponent<T>();
            else
                Destroy(gameObject);
        }
    }
}
