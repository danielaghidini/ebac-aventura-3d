using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Atualiza o preenchimento de uma imagem. Serve para vida, balas ou o que precisar
public class UIFillUpdater : MonoBehaviour
{
    public Image uiImage;

    [Header("Animation")]
    public float duration = 0.1f;
    public Ease ease = Ease.Linear;

    private Tween _currentTween;

    private void OnValidate()
    {
        if (uiImage == null) uiImage = GetComponent<Image>();
    }

    // Recebe o valor maximo e o atual e faz a conta
    public void UpdateValue(float max, float current)
    {
        if (_currentTween != null) _currentTween.Kill();
        _currentTween = uiImage.DOFillAmount(current / max, duration).SetEase(ease);
    }
}
