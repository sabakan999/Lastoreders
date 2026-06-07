using UnityEngine;

public class Glitch_BgmSwap : GlitchEffectBase
{
    [Header("フェード時間")]
    public float fadeTime = 5f;

    private bool activated = false;

    public override void Activate(ShoppingPageManager page)
    {
        if (activated) return;
        activated = true;

        if (BgmManager.Instance != null)
        {
            BgmManager.Instance.SwapToCreepy(fadeTime);
            Debug.Log("[Glitch_BgmSwap] 不気味BGMへフェード開始");
        }
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (!activated) return;
        activated = false;

        if (BgmManager.Instance != null)
        {
            BgmManager.Instance.ReturnToNormalInstant();
            Debug.Log("[Glitch_BgmSwap] 通常BGMへ即復帰");
        }
    }
}
