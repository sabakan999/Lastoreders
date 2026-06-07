using UnityEngine;
using System.Collections.Generic;

public class Glitch_SwapDetail : GlitchEffectBase
{
    [Header("差し替える商品候補")]
    [Tooltip("詳細ページに表示される商品に差し替えたい商品を登録")]
    public List<ProductData> swapTargets = new List<ProductData>();

    // 差し替えマップ（元の商品 → 差し替え商品）
    private Dictionary<ProductData, ProductData> swapMap = new Dictionary<ProductData, ProductData>();

    public override void Activate(ShoppingPageManager page)
    {
        if (page == null || page.CurrentItems == null || page.CurrentItems.Count == 0) return;
        if (swapTargets.Count == 0) return;

        // ランダムで1つだけ異変対象を選ぶ
        var itemToSwap = page.CurrentItems[Random.Range(0, page.CurrentItems.Count)];
        if (itemToSwap == null) return;

        var swapData = swapTargets[Random.Range(0, swapTargets.Count)];
        if (swapData == null) return;

        // マップに登録（元の商品データ → 差し替え商品データ）
        var originalData = itemToSwap.GetProductData();
        if (originalData == null) return;

        swapMap[originalData] = swapData;

        // DetailPageManager に差し替えマップを渡す
        DetailPageManager.Instance.SetSwapMap(swapMap);

        var sprite = itemToSwap.GetAssignedProductSprite();
        string spriteName = (sprite != null) ? sprite.name : "商品";
        Debug.Log($"🌀 異変発生！「{spriteName}」の詳細が「{swapData.productName}」に置き換わる");
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (swapMap == null || swapMap.Count == 0) return;

        // 差し替えマップをクリア
        swapMap.Clear();
        DetailPageManager.Instance.ClearSwapMap();

        Debug.Log("🌀 異変解除！詳細ページ差し替えを元に戻しました");
    }
}