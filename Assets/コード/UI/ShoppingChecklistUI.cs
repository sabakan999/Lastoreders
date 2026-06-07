using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ShoppingChecklistUI : MonoBehaviour
{
    [Header("1行分のテキストプレハブ")]
    public GameObject textPrefab; // Text または TextMeshProUGUI

    [Header("表示する親オブジェクト")]
    public Transform listParent;

    // 各行を保持
    private class Row
    {
        public ProductData product;
        public Text text;
    }

    private List<Row> rows = new List<Row>();

    [Header("初期表示用の商品リスト")]
    public List<ProductData> initialProducts; // インスペクターでセット

    void Start()
    {
        // ゲーム開始時にチェックリストを生成
        if (initialProducts != null && initialProducts.Count > 0)
        {
            BuildChecklist(initialProducts);
        }
        else
        {
            Debug.LogWarning("initialProducts がセットされていませんよん");
        }
    }

    /// <summary>
    /// 目的商品8個のリストを受け取り、チェックリストを生成する
    /// </summary>
    public void BuildChecklist(List<ProductData> targetProducts)
    {
        // 安全チェック
        if (textPrefab == null || listParent == null)
        {
            Debug.LogError("ChecklistUI の prefab または parent が設定されてにゃいよ");
            return;
        }

        // 既存の行を削除
        foreach (Transform child in listParent)
            Destroy(child.gameObject);

        rows.Clear();

        // 目的商品8個のテキスト行を生成
        foreach (var product in targetProducts)
        {
            var obj = Instantiate(textPrefab, listParent);
            var txt = obj.GetComponent<Text>();

            if (txt == null)
            {
                Debug.LogError("textPrefab に Text コンポーネントがありません！");
                continue;
            }

            txt.text = product.productName;

            rows.Add(new Row
            {
                product = product,
                text = txt
            });
        }
    }

    /// <summary>
    /// 購入されたら該当行の色を変える（名前比較）
    /// </summary>
   public void MarkAsPurchased(ProductData purchased)
{
    Debug.Log($"[Checklist] MarkAsPurchased called with: {(purchased==null? "NULL": purchased.productName)}");

    if (purchased == null)
    {
        Debug.LogWarning("[Checklist] purchased is null");
        return;
    }

    foreach (var row in rows)
    {
        var rowName = row.product == null ? "NULL" : row.product.productName;
        Debug.Log($"[Checklist] comparing row: '{rowName}'  <-vs->  purchased: '{purchased.productName}'");

        // 余分な空白や大文字小文字差を無視して比較
        if (!string.IsNullOrEmpty(rowName) &&
            rowName.Trim().ToLowerInvariant() == purchased.productName.Trim().ToLowerInvariant())
        {
            // 色をわかりやすいグレーに変更
            row.text.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            Debug.Log($"[Checklist] MATCH! Changed color for '{rowName}'");
            return;
        }
    }

    Debug.LogWarning("[Checklist] No matching row found for purchased product.");
}
}
