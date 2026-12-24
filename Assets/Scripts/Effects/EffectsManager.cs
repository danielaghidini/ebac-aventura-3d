using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ebac.Core.Singleton;

// Muda os efeitos do Post Processing durante o jogo
public class EffectsManager : Singleton<EffectsManager>
{
    public Volume processVolume;
    public float duration = 0.3f;

    [SerializeField] private Vignette _vignette;

    public void ChangeVignette()
    {
        // Se ja estava piscando, comeca de novo
        StopAllCoroutines();
        StartCoroutine(FlashColorVignette());
    }

    // A borda vai do preto para o vermelho e depois volta
    IEnumerator FlashColorVignette()
    {
        // Pega o Vignette que esta no profile do volume
        processVolume.profile.TryGet(out _vignette);

        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            _vignette.color.Override(Color.Lerp(Color.black, Color.red, time / duration));
            yield return null;
        }

        time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            _vignette.color.Override(Color.Lerp(Color.red, Color.black, time / duration));
            yield return null;
        }
    }
}
