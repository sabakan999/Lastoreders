using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DetailPageManager : MonoBehaviour
{
    public static DetailPageManager Instance;

    [Header("ページ参照")]
    public GameObject shoppingPage;
    public GameObject detailPage;

    [Header("基本情報")]
    public Text productNameText;
    public Image productImage;
    public Text priceText;
    public Button purchaseButton;
    public Text purchaseButtonText;

    [Header("説明パート")]
    public Text descriptionShortText;
    public Text descriptionLongText;
    public Image subImage1;
    public Text descriptionExtraText;
    public Image subImage2;
    public GameObject videoArea;
    public Text cautionText;

    [Header("ボタン")]
    public Button backButton;

    [Header("スクロール制御")]
    public ScrollRect detailScrollRect;

    private ProductData currentData;
    private ShoppingPageManager manager;

    [Header("購入失敗ポップアップ")]
public PurchaseFailPopupUI purchaseFailPopup;

    // 購入不能な商品（異変用）
private HashSet<ProductData> disabledPurchaseProducts = new HashSet<ProductData>();

    //異変差し替え用マップ
    private Dictionary<ProductData, ProductData> swapMap = new Dictionary<ProductData, ProductData>();

    void Awake()
    {
        Instance = this;
        detailPage.SetActive(false);
        Debug.Log("[DetailPageManager] Awake: インスタンス初期化完了");
    }

    void Start()
    {
        manager = FindAnyObjectByType<ShoppingPageManager>();
        Debug.Log("[DetailPageManager] Start: ShoppingPageManager を取得");
    }

    // 異変差し替えマップを設定
    public void SetSwapMap(Dictionary<ProductData, ProductData> map)
    {
        swapMap = map;
    }

    // 異変差し替えマップをクリア
    public void ClearSwapMap()
    {
        swapMap.Clear();
    }

    public void ShowDetail(ProductData data)
    {
        if (data == null)
        {
            Debug.LogError("[DetailPageManager] ShowDetail: data が null です！");
            return;
        }

        // 異変差し替えがある場合は置き換え
        if (swapMap != null && swapMap.ContainsKey(data))
        {
            Debug.Log($"詳細ページ差し替え: {data.productName} → {swapMap[data].productName}");
            data = swapMap[data];
        }

        Debug.Log($"[DetailPageManager] ShowDetail: 商品名 = {data.productName}");

        currentData = data;

        shoppingPage.SetActive(false);
        detailPage.SetActive(true);

        if (detailScrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            detailScrollRect.verticalNormalizedPosition = 1f;
            Debug.Log("[DetailPageManager] スクロール位置を初期化");
        }

        // 基本情報
        productNameText.text = data.productName;
        productImage.sprite = data.productImage;
        priceText.text = "¥" + data.price.ToString("N0");

        // 説明
        descriptionShortText.text = data.descriptionShort;
        descriptionLongText.text = data.descriptionLong;
        descriptionExtraText.text = data.descriptionExtra;
        cautionText.text = data.caution;

        subImage1.gameObject.SetActive(data.subImage1 != null);
        if (data.subImage1 != null) subImage1.sprite = data.subImage1;

        subImage2.gameObject.SetActive(data.subImage2 != null);
        if (data.subImage2 != null) subImage2.sprite = data.subImage2;

        if (videoArea != null)
            videoArea.SetActive(data.hasVideo);

        Debug.Log("[DetailPageManager] UI情報を更新完了");

        // 戻るボタン設定
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(() =>
        {
            Debug.Log("[DetailPageManager] 戻るボタンが押されました");
            detailPage.SetActive(false);
            shoppingPage.SetActive(true);
        });

        UpdatePurchaseButton();
    }

    private void UpdatePurchaseButton()
    {
        purchaseButton.onClick.RemoveAllListeners();

        if (manager == null) manager = FindAnyObjectByType<ShoppingPageManager>();

        if (manager.IsAlreadyPurchased(currentData))
        {
            purchaseButton.interactable = false;
            purchaseButtonText.text = "購入済み";
            Debug.Log($"[DetailPageManager] 購入済み: {currentData.productName}");
            return;
        }

        purchaseButton.interactable = true;
        purchaseButtonText.text = "購入する";
        purchaseButton.onClick.AddListener(OnPurchaseButtonClicked);
        Debug.Log($"[DetailPageManager] 購入ボタンを有効化: {currentData.productName}");
    }

    private void OnPurchaseButtonClicked()
    {
        Debug.Log($"[DetailPageManager] 購入ボタンが押されました: {currentData.productName}");

// 購入不能異変チェック
if (disabledPurchaseProducts.Contains(currentData))
{
    Debug.Log($"🌀 購入失敗演出: {currentData.productName}");

    purchaseFailPopup?.Show();
    return;
}


        if (manager == null)
        {
            Debug.LogWarning("[DetailPageManager] manager が null のため購入処理を中断");
            return;
        }

        if (manager.creepyProducts.Contains(currentData) || currentData.isCreepyProduct)
        {
            Debug.LogWarning($"[DetailPageManager] 不気味商品を購入 → ゲームオーバー: {currentData.productName}");
            TriggerGameOver("不気味な商品を購入してしまった…");
            return;
        }

        if (manager.targetProducts.Contains(currentData) || currentData.isTargetProduct)
        {
            Debug.Log($"[DetailPageManager] 目的商品を購入: {currentData.productName}");
            manager.AddTargetPurchase(currentData);
        }

        manager.RegisterPurchased(currentData);

        if (manager.checklistUI != null)
        {
            manager.checklistUI.MarkAsPurchased(currentData);
            Debug.Log($"[DetailPageManager] チェックリスト更新: {currentData.productName}");
        }

        UpdatePurchaseButton();
    }

    private void TriggerGameOver(string reason)
    {
        Debug.Log($"[DetailPageManager]ゲームオーバー発生: {reason}");
        PlayerPrefs.SetString("GameOverReason", reason);
        SceneManager.LoadScene("GameOverScene");
    }

    public void SetPurchaseDisabledProducts(IEnumerable<ProductData> products)
{
    disabledPurchaseProducts.Clear();

    foreach (var p in products)
        disabledPurchaseProducts.Add(p);
}

public void ClearPurchaseDisabledProducts()
{
    disabledPurchaseProducts.Clear();
}
}