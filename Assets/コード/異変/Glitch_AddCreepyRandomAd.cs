using UnityEngine;

public class Glitch_AddCreepyRandomAd : GlitchEffectBase
{
    [Header("対象：ランダム広告")]
    public AdBannerRandomSwitcher targetAd;

    public override void Activate(ShoppingPageManager page)
    {
        if (targetAd == null) return;

        targetAd.ActivateGlitch();
        Debug.Log("👁 ランダム広告の異変が発生");
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (targetAd == null) return;

        targetAd.DeactivateGlitch();
        Debug.Log("🧼 ランダム広告の異変を解除");
    }
}
