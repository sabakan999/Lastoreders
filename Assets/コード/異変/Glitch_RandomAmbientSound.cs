using UnityEngine;
using System.Collections;

public class Glitch_RandomAmbientSound : GlitchEffectBase
{
    [Header("使用するAudioSource（事前に用意する）")]
    public AudioSource ambientSource;

    [Header("効果音候補")]
    public AudioClip[] ambientClips;

    [Header("再生設定")]
    public float intervalMin = 5f;
    public float intervalMax = 12f;

    public float fadeInTime = 2f;
    public float fadeOutTime = 2f;
    public float maxVolume = 0.25f;

    private Coroutine loopCoroutine;
    private bool active = false;

    public override void Activate(ShoppingPageManager page)
    {
        if (active) return;
        active = true;

        if (ambientSource == null)
        {
            Debug.LogWarning("[Glitch_RandomAmbientSound] AudioSource未設定");
            return;
        }

        if (ambientClips == null || ambientClips.Length == 0)
        {
            Debug.LogWarning("[Glitch_RandomAmbientSound] クリップ未設定");
            return;
        }

        // ランダム抽選
        ambientSource.clip = ambientClips[Random.Range(0, ambientClips.Length)];
        ambientSource.loop = false;
        ambientSource.volume = 0f;

        loopCoroutine = page.StartCoroutine(AmbientLoop());

        Debug.Log("[Glitch_RandomAmbientSound] 不気味効果音開始");
    }

    public override void Clear(ShoppingPageManager page)
    {
        active = false;

        if (loopCoroutine != null)
            page.StopCoroutine(loopCoroutine);

        if (ambientSource != null)
            ambientSource.Stop();

        Debug.Log("[Glitch_RandomAmbientSound] 効果音停止");
    }

    IEnumerator AmbientLoop()
    {
        while (active)
        {
            float wait = Random.Range(intervalMin, intervalMax);
            yield return new WaitForSeconds(wait);

            yield return PlayOneCycle();
        }
    }

    IEnumerator PlayOneCycle()
    {
        ambientSource.volume = 0f;
        ambientSource.Play();

        // フェードイン
        float t = 0;
        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            ambientSource.volume = Mathf.Lerp(0f, maxVolume, t / fadeInTime);
            yield return null;
        }

        // 再生終了まで待機
        while (ambientSource.isPlaying)
            yield return null;

        // フェードアウト（保険）
        t = 0;
        while (t < fadeOutTime)
        {
            t += Time.deltaTime;
            ambientSource.volume = Mathf.Lerp(maxVolume, 0f, t / fadeOutTime);
            yield return null;
        }
    }
}
