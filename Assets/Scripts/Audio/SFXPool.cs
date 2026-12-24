using System.Collections.Generic;
using UnityEngine;
using Ebac.Core.Singleton;

// Varios Audio Sources em fila, assim um som nao corta o outro
public class SFXPool : Singleton<SFXPool>
{
    public int poolSize = 10;

    private List<AudioSource> _audioSourceList;
    private int _index = 0;

    protected override void Awake()
    {
        base.Awake();
        CreatePool();
    }

    private void CreatePool()
    {
        _audioSourceList = new List<AudioSource>();

        for (int i = 0; i < poolSize; i++)
        {
            CreateAudioSourceItem();
        }
    }

    private void CreateAudioSourceItem()
    {
        GameObject go = new GameObject("SFX_Pool");
        go.transform.SetParent(gameObject.transform);
        _audioSourceList.Add(go.AddComponent<AudioSource>());
    }

    public void Play(SFXType sfxType)
    {
        if (sfxType == SFXType.NONE) return;

        var sfx = SoundManager.Instance.GetSFXByType(sfxType);
        _audioSourceList[_index].clip = sfx.audioClip;
        _audioSourceList[_index].Play();

        // Passa para o proximo; no fim da lista, volta para o primeiro
        _index++;
        if (_index >= _audioSourceList.Count) _index = 0;
    }
}
