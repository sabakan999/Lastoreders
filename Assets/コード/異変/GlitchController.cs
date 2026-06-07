using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GlitchController : MonoBehaviour
{
    [Header("異変設定")]
    public float glitchChance = 0.3f;

    [Tooltip("登録された異変エフェクト（インスペクタで追加）")]
    public List<GlitchEffectBase> glitchEffects = new List<GlitchEffectBase>();

    private GlitchEffectBase activeGlitch;

    public void TryTriggerGlitch(ShoppingPageManager page)
    {
        ClearGlitch(page);

        if (page == null) return;
        if (Random.value > glitchChance) return;
        if (glitchEffects.Count == 0) return;

        // =========================
        // ★ 全目的商品購入後は
        // ★ 購入不可異変だけ除外
        // =========================
        List<GlitchEffectBase> candidates = glitchEffects;

        if (page.IsClearReady())
        {
            candidates = glitchEffects
                .Where(g => !(g is Glitch_DisableTargetPurchase))
                .ToList();

            if (candidates.Count == 0) return;
        }

        var chosen = candidates[Random.Range(0, candidates.Count)];
        activeGlitch = chosen;
        chosen.Activate(page);
    }

    public void ClearGlitch(ShoppingPageManager page)
    {
        if (activeGlitch != null)
        {
            activeGlitch.Clear(page);
            activeGlitch = null;
        }
    }

    // ★ 特定の異変だけ消す用（全購入時に使う）
    public void ClearGlitchOfType<T>(ShoppingPageManager page)
        where T : GlitchEffectBase
    {
        if (activeGlitch is T)
        {
            activeGlitch.Clear(page);
            activeGlitch = null;
        }
    }

    public bool HasActiveGlitch => activeGlitch != null;
}