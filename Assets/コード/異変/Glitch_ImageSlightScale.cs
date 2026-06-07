using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class Glitch_ImageSlightScale : GlitchEffectBase
{
    [Header("拡大倍率")]
    public float scaleMultiplier = 1.15f;

    [Header("拡大アニメ時間")]
    public float tweenDuration = 0.2f;

    private ProductItemUI targetItem;
    private Vector3 originalScale;
    private Tween scaleTween;

    public override void Activate(ShoppingPageManager page)
    {
        var items = page.CurrentItems;
        if (items == null || items.Count == 0) return;

        // ランダムで1つ選ぶ
        targetItem = items[Random.Range(0, items.Count)];
        if (targetItem == null || targetItem.productImage == null) return;

        RectTransform rect = targetItem.productImage.rectTransform;

        // 元のスケール保存
        originalScale = rect.localScale;

        // 既存Tweenがあれば殺す
        scaleTween?.Kill();

        // 少しだけ拡大
        scaleTween = rect.DOScale(originalScale * scaleMultiplier, tweenDuration)
                         .SetEase(Ease.OutQuad);

        Debug.Log($"🌀 画像拡大異変: {targetItem.name}");
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (targetItem == null || targetItem.productImage == null) return;

        RectTransform rect = targetItem.productImage.rectTransform;

        scaleTween?.Kill();
        rect.localScale = originalScale;

        targetItem = null;
    }
}
