using UnityEngine;
using DG.Tweening;

// Faz o objeto piscar com uma cor quando leva dano
public class FlashColor : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public SkinnedMeshRenderer skinnedMeshRenderer;

    [Header("Setup")]
    public Color color = Color.red;
    public float duration = 0.1f;
    public string colorParameter = "_EmissionColor";

    private Tween _currentTween;

    // Pega o mesh sozinho quando o script e colocado no objeto
    private void OnValidate()
    {
        if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
        if (skinnedMeshRenderer == null) skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
    }

    public void Flash()
    {
        // So pisca de novo quando o anterior terminar
        if (_currentTween.IsActive()) return;

        if (meshRenderer != null)
            _currentTween = meshRenderer.material.DOColor(color, colorParameter, duration).SetLoops(2, LoopType.Yoyo);

        if (skinnedMeshRenderer != null)
            _currentTween = skinnedMeshRenderer.material.DOColor(color, colorParameter, duration).SetLoops(2, LoopType.Yoyo);
    }
}
