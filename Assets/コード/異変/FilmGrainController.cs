using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FilmGrainController : MonoBehaviour
{
    public Volume volume;

    private FilmGrain filmGrain;

    void Awake()
    {
        if (volume.profile.TryGet(out filmGrain))
        {
            filmGrain.active = false; // 初期はOFF
        }
    }

    public void EnableNoise(float intensity = 0.8f)
    {
        if (filmGrain == null) return;

        filmGrain.intensity.value = intensity;
        filmGrain.active = true;
    }

    public void DisableNoise()
    {
        if (filmGrain == null) return;

        filmGrain.active = false;
    }
}
