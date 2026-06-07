using UnityEngine;
using DG.Tweening;

public class Glitch_ShakeItem : GlitchEffectBase
{
    [Header("揺れ設定（カタカタ震え仕様）")]
    public float shakeDuration = 0.12f;      // 超短い周期
    public float shakeStrength = 3f;         // 小さめ揺れ
    public int vibrato = 80;                 // めちゃ細かい振動

    private RectTransform shakingTarget;
    private Vector2 originalPos;

    public override void Activate(ShoppingPageManager page)
    {
        var items = page.CurrentItems;

        if (items == null || items.Count == 0)
        {
            Debug.LogWarning("⚠️ 商品リストが空で揺らせません");
            return;
        }

        // ランダムで1つ選ぶ
        var randomItem = items[Random.Range(0, items.Count)];

        shakingTarget = randomItem.GetComponent<RectTransform>();
        originalPos = shakingTarget.anchoredPosition;

        // 💥 カタカタ震える揺れ
        shakingTarget.DOShakeAnchorPos(
            duration: shakeDuration,
            strength: shakeStrength,
            vibrato: vibrato,
            randomness: 15,      // ランダム性は少し低く
            snapping: false,
            fadeOut: false       // ← 連続させるのでフェードしない
        )
        .SetLoops(-1, LoopType.Restart)       // 常にカタカタ振動
        .SetEase(Ease.Linear);                // 一定速度
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (shakingTarget != null)
        {
            shakingTarget.DOKill();
            shakingTarget.anchoredPosition = originalPos;
        }
    }
}
