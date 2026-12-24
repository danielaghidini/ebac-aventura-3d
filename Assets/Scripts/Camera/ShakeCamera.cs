using UnityEngine;
using Unity.Cinemachine;
using Ebac.Core.Singleton;

// Faz a camera do Cinemachine tremer por um tempo
public class ShakeCamera : Singleton<ShakeCamera>
{
    public CinemachineCamera virtualCamera;
    public float shakeTime;

    [Header("Shake Values")]
    public float amplitude = 2f;
    public float frequency = 2f;
    public float time = 0.3f;

    private CinemachineBasicMultiChannelPerlin _noise;

    private void Start()
    {
        _noise = virtualCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void Shake()
    {
        Shake(amplitude, frequency, time);
    }

    public void Shake(float amplitude, float frequency, float time)
    {
        _noise.AmplitudeGain = amplitude;
        _noise.FrequencyGain = frequency;
        shakeTime = time;
    }

    private void Update()
    {
        if (shakeTime > 0)
        {
            shakeTime -= Time.deltaTime;
        }
        else
        {
            // Acabou o tempo: a camera para de tremer
            _noise.AmplitudeGain = 0f;
            _noise.FrequencyGain = 0f;
        }
    }
}
