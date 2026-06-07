using UnityEngine;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// 5個目の商品が見えるたびに一瞬不気味な画像に変化する異変（異変ごとにランダム抽選）
/// </summary>
public class GlitchImageFlash : GlitchEffectBase
{
    [Header("参照")]
    public ShoppingPageManager shoppingPageManager;
    public ScrollRect scrollRect;
    public Canvas uiCanvas;

    [Header("設定")]
    public Sprite[] creepySprites;      // 複数パターン
    public float glitchDuration = 0.4f; // 表示時間
    public float checkInterval = 0.1f;  // 判定間隔

    private Coroutine runningCoroutine;
    private bool isVisible = false;
    private bool isFlashing = false;
    private ProductItemUI targetItem;
    private Sprite originalSprite;
    private Sprite selectedCreepySprite; // ← 今回の異変で選ばれた不気味画像

    public override void Activate(ShoppingPageManager page)
    {
        if (page == null || page.CurrentItems == null || page.CurrentItems.Count < 5)
        {
            Debug.LogWarning("[GlitchImageFlash] 商品が5個未満のため発動できません。");
            return;
        }

        if (creepySprites == null || creepySprites.Length == 0)
        {
            Debug.LogWarning("[GlitchImageFlash] creepySprites が設定されていません。");
            return;
        }

        if (scrollRect == null)
        {
            Debug.LogWarning("[GlitchImageFlash] scrollRect が未設定です。");
            return;
        }

        if (uiCanvas == null)
        {
            uiCanvas = page.GetComponentInParent<Canvas>();
        }

        targetItem = page.CurrentItems[4]; // 🎯 5個目固定
        if (targetItem == null || targetItem.productImage == null)
        {
            Debug.LogWarning("[GlitchImageFlash] 対象の5個目商品が不明です。");
            return;
        }

        originalSprite = targetItem.productImage.sprite;

        // 🎲 今回の異変で使用する不気味画像を1枚ランダムで決定
        selectedCreepySprite = creepySprites[Random.Range(0, creepySprites.Length)];
        Debug.Log($"👁‍🗨 異変『画像フラッシュ』発動中（今回の画像: {selectedCreepySprite.name}）");

        runningCoroutine = StartCoroutine(MonitorVisibility());
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (runningCoroutine != null)
        {
            StopCoroutine(runningCoroutine);
            runningCoroutine = null;
        }

        if (targetItem != null && targetItem.productImage != null)
        {
            targetItem.productImage.sprite = originalSprite;
        }

        Debug.Log("✅ 異変『画像フラッシュ』解除");
    }

    private IEnumerator MonitorVisibility()
    {
        while (true)
        {
            bool currentlyVisible = IsRectTransformVisible(
                targetItem.productImage.rectTransform,
                scrollRect.viewport
            );

            // 👀 画面に見えた瞬間
            if (currentlyVisible && !isVisible && !isFlashing)
            {
                Debug.Log("😨 不気味な画像が表示された！（5番目の商品）");
                StartCoroutine(FlashImage());
            }

            isVisible = currentlyVisible;
            yield return new WaitForSeconds(checkInterval);
        }
    }

    private IEnumerator FlashImage()
    {
        isFlashing = true;

        // 🧟 一瞬だけ不気味画像へ
        targetItem.productImage.sprite = selectedCreepySprite;

        yield return new WaitForSeconds(glitchDuration);

        // 🎭 元に戻す
        var assigned = targetItem.GetAssignedProductSprite();
        targetItem.productImage.sprite = assigned != null ? assigned : originalSprite;

        isFlashing = false;
    }

    private bool IsRectTransformVisible(RectTransform target, RectTransform viewport)
    {
        if (target == null || viewport == null) return false;

        Vector3[] worldCorners = new Vector3[4];
        target.GetWorldCorners(worldCorners);

        Camera cam = uiCanvas != null ? uiCanvas.worldCamera : null;

        foreach (var corner in worldCorners)
        {
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, corner);
            if (RectTransformUtility.RectangleContainsScreenPoint(viewport, screenPoint, cam))
            {
                return true;
            }
        }

        return false;
    }
}
