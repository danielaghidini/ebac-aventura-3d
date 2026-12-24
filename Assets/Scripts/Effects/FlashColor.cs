using UnityEngine;
using DG.Tweening;

// Faz o objeto piscar com uma cor quando leva dano
public class FlashColor : MonoBehaviour
{
    public MeshRenderer meshRenderer;

    [Header("Setup")]
    public Color color = Color.red;
    public float duration = 0.1f;

    private Tween _currentTween;

    public void Flash()
    {
        // So pisca de novo quando o anterior terminar
        if (!_currentTween.IsActive())
            _currentTween = meshRenderer.material.DOColor(color, "_EmissionColor", duration).SetLoops(2, LoopType.Yoyo);
    }
}
