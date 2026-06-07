using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;

public class Glitch_FadeInOverlayImage : GlitchEffectBase
{
    [Header("フェード表示に使う専用Image")]
    public Image overlayImage;

    [Header("表示する不気味画像")]
    public List<Sprite> creepyImages = new List<Sprite>();

    [Header("最大アルファ値（かなり薄く）")]
    [Range(0f, 1f)]
    public float targetAlpha = 0.15f;

    [Header("フェードイン時間")]
    public float fadeDuration = 6f;

    private Tween fadeTween;

    public override void Activate(ShoppingPageManager page)
    {
        Debug.Log("🌀 フェードイン画像異変 発動");

        if (overlayImage == null)
        {
            Debug.LogWarning("🌀 overlayImage が設定されていません");
            return;
        }

        if (creepyImages.Count == 0)
        {
            Debug.LogWarning("🌀 creepyImages が未設定");
            return;
        }

        // ランダム画像設定
        overlayImage.sprite =
            creepyImages[Random.Range(0, creepyImages.Count)];

        // 初期化
        overlayImage.color = new Color(1, 1, 1, 0);
        overlayImage.gameObject.SetActive(true);

        fadeTween?.Kill();

        // ゆっくりフェードイン
        fadeTween = overlayImage
            .DOFade(targetAlpha, fadeDuration)
            .SetEase(Ease.Linear);

        Debug.Log("🌀 フェードイン開始");
    }

    public override void Clear(ShoppingPageManager page)
    {
        Debug.Log("🌀 フェードイン画像異変 解除");

        if (overlayImage == null) return;

        fadeTween?.Kill();

        overlayImage.color = new Color(1, 1, 1, 0);
        overlayImage.sprite = null;
        overlayImage.gameObject.SetActive(false);
    }
}
