using System.Collections.Generic;
using UnityEngine;
using Ebac.Core.Singleton;

// Sabe qual foi o ultimo checkpoint e onde o jogador deve renascer
public class CheckpointManager : Singleton<CheckpointManager>
{
    public int lastCheckpointKey = 0;
    public List<CheckpointBase> checkpoints;

    public bool HasCheckpoint()
    {
        return lastCheckpointKey > 0;
    }

    // So salva se for um checkpoint mais para frente
    public void SaveCheckpoint(int i)
    {
        if (i > lastCheckpointKey) lastCheckpointKey = i;
    }

    public Vector3 GetPositionFromLastCheckpoint()
    {
        var checkpoint = checkpoints.Find(i => i.key == lastCheckpointKey);
        return checkpoint.transform.position;
    }
}
