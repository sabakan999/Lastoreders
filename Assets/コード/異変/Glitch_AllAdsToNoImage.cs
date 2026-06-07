using UnityEngine;

public class Glitch_AllAdsToNoImage : GlitchEffectBase
{
    [Header("対象スライダー広告")]
    public AdBannerSlider[] sliderAds;

    [Header("対象ランダム広告")]
    public AdBannerRandomSwitcher[] randomAds;

    public override void Activate(ShoppingPageManager page)
    {
        foreach (var ad in sliderAds)
        {
            if (ad != null) ad.ActivateNoImage();
        }

        foreach (var ad in randomAds)
        {
            if (ad != null) ad.ActivateNoImage();
        }

        Debug.Log("🟥 全広告 NoImage 異変 発動");
    }

    public override void Clear(ShoppingPageManager page)
    {
        foreach (var ad in sliderAds)
        {
            if (ad != null) ad.DeactivateNoImage();
        }

        foreach (var ad in randomAds)
        {
            if (ad != null) ad.DeactivateNoImage();
        }

        Debug.Log("🟩 全広告 NoImage 異変 解除");
    }
}
