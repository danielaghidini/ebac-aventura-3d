using System.Collections.Generic;
using UnityEngine;
using Ebac.Core.Singleton;

// Tipos de musica do jogo
public enum MusicType
{
    TYPE_01
}

// Tipos de efeito sonoro do jogo
public enum SFXType
{
    NONE,
    COIN,
    LIFE_PACK,
    SHOOT,
    JUMP,
    DAMAGE,
    CHECKPOINT
}

// Guarda todas as musicas e efeitos em um lugar so
public class SoundManager : Singleton<SoundManager>
{
    public List<MusicSetup> musicSetups;
    public List<SFXSetup> sfxSetups;

    public MusicSetup GetMusicByType(MusicType musicType)
    {
        return musicSetups.Find(i => i.musicType == musicType);
    }

    public SFXSetup GetSFXByType(SFXType sfxType)
    {
        return sfxSetups.Find(i => i.sfxType == sfxType);
    }

    public bool IsSoundOn()
    {
        return AudioListener.volume > 0;
    }

    // Liga ou desliga todo o som do jogo
    public void ToggleSound()
    {
        AudioListener.volume = IsSoundOn() ? 0 : 1;
    }
}

[System.Serializable]
public class MusicSetup
{
    public MusicType musicType;
    public AudioClip audioClip;
}

[System.Serializable]
public class SFXSetup
{
    public SFXType sfxType;
    public AudioClip audioClip;
}
