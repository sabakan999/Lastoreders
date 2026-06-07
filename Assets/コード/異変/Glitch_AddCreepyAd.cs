public class Glitch_AddCreepyAd : GlitchEffectBase
{
    public AdBannerSlider targetAd;

    public override void Activate(ShoppingPageManager page)
    {
        if (targetAd == null) return;
        targetAd.ActivateGlitch();
    }

    public override void Clear(ShoppingPageManager page)
    {
        
        if (targetAd == null) return;
        targetAd.DeactivateGlitch();
    }
}
