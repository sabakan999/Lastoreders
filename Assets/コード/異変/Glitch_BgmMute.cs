using UnityEngine;
using System.Collections;

public class Glitch_BgmMute : GlitchEffectBase
{
    [Header("消えるまでの時間")]
    public float minDelay = 3f;
    public float maxDelay = 8f;

    private Coroutine muteCoroutine;
    private bool isMuted = false;

    public override void Activate(ShoppingPageManager page)
    {
        if (BgmManager.Instance == null) return;

        muteCoroutine = StartCoroutine(MuteAfterDelay());
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (muteCoroutine != null)
            StopCoroutine(muteCoroutine);

        if (BgmManager.Instance != null && isMuted)
        {
            // 即戻す
            BgmManager.Instance.ReturnToNormalInstant();
        }

        isMuted = false;
    }

    IEnumerator MuteAfterDelay()
    {
        float wait = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(wait);

        if (BgmManager.Instance != null)
        {
            // 即ミュート
            BgmManager.Instance.normalSource.volume = 0f;
            BgmManager.Instance.creepySource.volume = 0f;

            isMuted = true;

            Debug.Log("[Glitch_BgmMute] BGMが突然消えました");
        }
    }
}
