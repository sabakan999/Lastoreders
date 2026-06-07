using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Glitch_DisableTargetPurchase : GlitchEffectBase
{
    private ProductData disabledProduct;

    [Header("購入失敗ポップアップ")]
    public PurchaseFailPopupUI purchaseFailPopup;

    public override void Activate(ShoppingPageManager page)
    {
        if (page == null || page.CurrentItems == null) return;
        if (page.targetProducts == null || page.targetProducts.Count == 0) return;

        // =========================
        // ★ 未購入の目的商品だけ抽出
        // =========================
        List<ProductData> unpurchasedTargets = page.targetProducts
            .Where(p => !page.IsAlreadyPurchased(p))
            .ToList();

        // 全部購入済み → 発生しない
        if (unpurchasedTargets.Count == 0)
        {
            disabledProduct = null;
            return;
        }

        // =========================
        // ★ 未購入から1つ選ぶ
        // =========================
        disabledProduct =
            unpurchasedTargets[Random.Range(0, unpurchasedTargets.Count)];

        // =========================
        // ★ ページに存在するか確認
        // =========================
        bool exists = page.CurrentItems
            .Any(item => item.GetProductData() == disabledProduct);

        if (!exists)
        {
            page.ForceAddProductToCurrentPage(disabledProduct);
        }

        // =========================
        // ★ 購入不能設定
        // =========================
        DetailPageManager.Instance
            .SetPurchaseDisabledProducts(new[] { disabledProduct });

        Debug.Log($"🌀 異変発生：未購入目的商品「{disabledProduct.productName}」が購入不能");
    }

    public override void Clear(ShoppingPageManager page)
    {
        if (disabledProduct == null) return;

        DetailPageManager.Instance.ClearPurchaseDisabledProducts();
        disabledProduct = null;

        Debug.Log("🌀 購入不能異変 解除");
    }
}