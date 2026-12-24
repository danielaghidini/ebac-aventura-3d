using UnityEngine;

namespace Boss
{
    // Quando o jogador entra no trigger, o chefao aparece
    public class BossTrigger : MonoBehaviour
    {
        public BossBase boss;
        public string tagToCheck = "Player";

        private void OnTriggerEnter(Collider other)
        {
            if (other.transform.tag != tagToCheck) return;

            boss.gameObject.SetActive(true);
            boss.SwitchState(BossAction.INIT);

            // So acontece uma vez
            gameObject.SetActive(false);
        }
    }
}
