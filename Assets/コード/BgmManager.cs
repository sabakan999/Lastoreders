using UnityEngine;
using System.Collections;

public class BgmManager : MonoBehaviour
{
    public static BgmManager Instance;

    [Header("Audio Sources")]
    public AudioSource normalSource;
    public AudioSource creepySource;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float normalVolume = 0.6f;
    [Range(0f, 1f)] public float creepyVolume = 0.4f;

    private Coroutine fadeCoroutine;

    void Awake()
    {
        // シーン専用なのでDontDestroyは使わない
        Instance = this;
    }

    void Start()
    {
        if (normalSource == null || creepySource == null)
        {
            Debug.LogWarning("[BgmManager] AudioSourceが設定されていません");
            return;
        }

        normalSource.volume = normalVolume;
        creepySource.volume = 0f;

        if (!normalSource.isPlaying)
            normalSource.Play();

        if (!creepySource.isPlaying)
            creepySource.Play();
    }

    // ============================
    // ▼ 不気味BGMへフェード
    // ============================
    public void SwapToCreepy(float fadeTime)
    {
        if (normalSource == null || creepySource == null) return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeBgm(
            normalSource.volume, 0f,
            creepySource.volume, creepyVolume,
            fadeTime));
    }

    // ============================
    // ▼ 即通常BGMへ戻す
    // ============================
    public void ReturnToNormalInstant()
    {
        if (normalSource == null || creepySource == null) return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        normalSource.volume = normalVolume;
        creepySource.volume = 0f;
    }

    // ============================
    // ▼ 音量調整（通常用）
    // ============================
    public void SetNormalVolume(float value)
    {
        normalVolume = Mathf.Clamp01(value);

        // 現在通常状態なら即反映
        if (creepySource.volume == 0f)
            normalSource.volume = normalVolume;
    }

    // ============================
    // ▼ 音量調整（不気味用）
    // ============================
    public void SetCreepyVolume(float value)
    {
        creepyVolume = Mathf.Clamp01(value);

        // 現在不気味状態なら即反映
        if (creepySource.volume > 0f)
            creepySource.volume = creepyVolume;
    }

    // ============================
    // ▼ フェード処理
    // ============================
    IEnumerator FadeBgm(
        float normalFrom, float normalTo,
        float creepyFrom, float creepyTo,
        float time)
    {
        float t = 0f;

        while (t < time)
        {
            t += Time.deltaTime;
            float lerp = t / time;

            normalSource.volume = Mathf.Lerp(normalFrom, normalTo, lerp);
            creepySource.volume = Mathf.Lerp(creepyFrom, creepyTo, lerp);

            yield return null;
        }

        normalSource.volume = normalTo;
        creepySource.volume = creepyTo;
    }
}
