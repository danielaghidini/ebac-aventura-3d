using UnityEngine;

// Totem: acende e salva o checkpoint quando o jogador chega perto
public class CheckpointBase : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public int key = 1;
    public string tagToCheck = "Player";

    private bool _checkpointActivated = false;

    private void Start()
    {
        TurnItOff();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_checkpointActivated && other.transform.tag == tagToCheck)
            CheckCheckpoint();
    }

    private void CheckCheckpoint()
    {
        TurnItOn();
        SaveCheckpoint();
    }

    private void TurnItOn()
    {
        meshRenderer.material.SetColor("_EmissionColor", Color.white);
    }

    private void TurnItOff()
    {
        meshRenderer.material.SetColor("_EmissionColor", Color.black);
    }

    private void SaveCheckpoint()
    {
        CheckpointManager.Instance.SaveCheckpoint(key);
        UIMessage.Instance.Show("Checkpoint ativo");
        _checkpointActivated = true;
    }
}
