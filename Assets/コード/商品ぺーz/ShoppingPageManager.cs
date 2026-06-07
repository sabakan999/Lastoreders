using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class ShoppingPageManager : MonoBehaviour
{
    [Header("商品データ")]
    public List<ProductData> allProducts = new List<ProductData>();

    [Header("不気味な商品リスト")]
    public List<ProductData> creepyProducts = new List<ProductData>();

    [Header("目的商品リスト")]
    public List<ProductData> targetProducts = new List<ProductData>();

    private List<ProductData> purchasedProducts = new List<ProductData>();

    [Header("目的商品設定")]
    [Range(0f, 1f)] public float targetProductChance = 0.3f;
    public int totalTargetProducts = 8;
    private int purchasedTargetCount = 0;

    private List<ProductData> purchasedTargets = new List<ProductData>();

    [Header("クリアボタン")]
    public Button confirmButton;
    private bool isClearReady = false;
    private Coroutine pulseCoroutine;

    [Header("白フェード用（Canvas直下Image）")]
    public Image whiteFadePanel;

    [Header("真エンド管理")]
    public ProductData trueEndingProduct;
    public int pageSwitchesForTrueEnd = 3;
    private int clearReadyPageSwitchCount = 0;
    private bool trueEndingMode = false;

    [Header("UI要素")]
    public GameObject productPrefab;
    public Transform contentParent;
    public Transform headerArea;
    public Transform footerArea;

    public Button nextButtonTop;
    public Button prevButtonTop;
    public Button nextButtonBottom;
    public Button prevButtonBottom;

    [Header("異変管理")]
    public GlitchController glitchController;

    private ScrollRect scrollRect;
    private int currentPage = 0;
    private const int itemsPerPage = 10;
    private List<ProductItemUI> currentItems = new List<ProductItemUI>();
    public List<ProductItemUI> CurrentItems => currentItems;

    public ShoppingChecklistUI checklistUI;

    void Start()
    {
        scrollRect = GetComponentInChildren<ScrollRect>();

        if (confirmButton != null)
        {
            confirmButton.gameObject.SetActive(false);
            confirmButton.interactable = false;
            confirmButton.onClick.AddListener(OnClickConfirmClear);
        }

        if (whiteFadePanel != null)
        {
            Color c = whiteFadePanel.color;
            c.a = 0f;
            whiteFadePanel.color = c;
        }

        if (checklistUI != null && targetProducts.Count > 0)
            checklistUI.BuildChecklist(targetProducts);

        ShowPage(0);

        nextButtonTop.onClick.AddListener(NextPage);
        prevButtonTop.onClick.AddListener(PrevPage);
        nextButtonBottom.onClick.AddListener(NextPage);
        prevButtonBottom.onClick.AddListener(PrevPage);
    }

    void ShowPage(int pageIndex)
    {
        if (!trueEndingMode)
            glitchController?.ClearGlitch(this);

        currentItems.Clear();

        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 1f;

        foreach (Transform child in contentParent)
        {
            if (child != headerArea && child != footerArea)
                Destroy(child.gameObject);
        }

        if (trueEndingMode)
        {
            ForceAddProductToCurrentPage(trueEndingProduct);
            currentPage = pageIndex;
            return;
        }

        var randomProducts = allProducts.OrderBy(x => Random.value).Take(itemsPerPage).ToList();

        bool showTarget = Random.value < targetProductChance;
        if (showTarget)
        {
            var availableTargets = targetProducts.Where(p => !purchasedTargets.Contains(p)).ToList();
            if (availableTargets.Count > 0)
            {
                var randomTarget = availableTargets[Random.Range(0, availableTargets.Count)];
                int replaceIndex = Random.Range(0, randomProducts.Count);
                randomProducts[replaceIndex] = randomTarget;
            }
        }

        int footerIndex = footerArea.GetSiblingIndex();

        foreach (var product in randomProducts)
        {
            var item = Instantiate(productPrefab, contentParent);
            item.transform.SetSiblingIndex(footerIndex++);

            var ui = item.GetComponent<ProductItemUI>();
            if (ui == null) continue;

            ui.SetData(product);
            currentItems.Add(ui);
        }

        prevButtonTop.interactable = prevButtonBottom.interactable = true;
        nextButtonTop.interactable = nextButtonBottom.interactable = true;

        currentPage = pageIndex;

        if (!trueEndingMode)
            glitchController?.TryTriggerGlitch(this);
    }

    void NextPage()
    {
        if (isClearReady && !trueEndingMode)
        {
            clearReadyPageSwitchCount++;
            if (clearReadyPageSwitchCount >= pageSwitchesForTrueEnd)
            {
                EnterTrueEndingMode();
                return;
            }
        }

        if (!trueEndingMode && glitchController != null && glitchController.HasActiveGlitch)
        {
            TriggerGameOver("異変があるのにページを進んでしまった…");
            return;
        }

        ShowPage(currentPage + 1);
    }

    void PrevPage()
    {
        if (isClearReady && !trueEndingMode)
        {
            clearReadyPageSwitchCount++;
            if (clearReadyPageSwitchCount >= pageSwitchesForTrueEnd)
            {
                EnterTrueEndingMode();
                return;
            }
        }

        if (!trueEndingMode && glitchController != null && !glitchController.HasActiveGlitch)
        {
            TriggerGameOver("異変がないのに前のページへ戻ってしまった…");
            return;
        }

        int nextPage = Mathf.Max(currentPage - 1, 0);
        ShowPage(nextPage);
    }

    void EnterTrueEndingMode()
    {
        trueEndingMode = true;

        foreach (Transform child in contentParent)
        {
            if (child != headerArea && child != footerArea)
                Destroy(child.gameObject);
        }

        currentItems.Clear();
        ForceAddProductToCurrentPage(trueEndingProduct);

        nextButtonTop.interactable = false;
        nextButtonBottom.interactable = false;
        prevButtonTop.interactable = false;
        prevButtonBottom.interactable = false;

        if (glitchController != null)
        {
            glitchController.ClearGlitch(this);
            glitchController.enabled = false;
        }

        if (BgmManager.Instance != null)
        {
            BgmManager.Instance.normalSource.Stop();
            BgmManager.Instance.creepySource.Stop();
        }
    }

    public void AddTargetPurchase(ProductData purchased)
    {
        if (!purchasedTargets.Contains(purchased))
        {
            purchasedTargets.Add(purchased);
            purchasedTargetCount++;

            if (purchasedTargetCount >= totalTargetProducts && !isClearReady)
            {
                isClearReady = true;

                //購入不可異変だけ解除
                glitchController?.ClearGlitchOfType<Glitch_DisableTargetPurchase>(this);

                if (confirmButton != null)
                {
                    confirmButton.gameObject.SetActive(true);
                    confirmButton.interactable = true;
                    pulseCoroutine = StartCoroutine(PulseButton());
                }
            }
        }
    }

    //GlitchController参照用
    public bool IsClearReady()
    {
        return isClearReady;
    }

    IEnumerator PulseButton()
    {
        Vector3 baseScale = Vector3.one;

        while (true)
        {
            float scale = 1f + Mathf.Sin(Time.time * 2f) * 0.05f;
            confirmButton.transform.localScale = baseScale * scale;
            yield return null;
        }
    }

    private void OnClickConfirmClear()
    {
        if (!isClearReady) return;

        if (pulseCoroutine != null)
            StopCoroutine(pulseCoroutine);

        confirmButton.interactable = false;
        StartCoroutine(FadeOutAndClear());
    }

    IEnumerator FadeOutAndClear()
    {
        if (whiteFadePanel == null)
        {
            TriggerGameClear();
            yield break;
        }

        float duration = 1.5f;
        float timer = 0f;
        Color c = whiteFadePanel.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, timer / duration);
            whiteFadePanel.color = c;
            yield return null;
        }

        TriggerGameClear();
    }

    private void TriggerGameClear()
    {
        if (trueEndingMode)
            SceneManager.LoadScene("TrueEndingScene");
        else
            SceneManager.LoadScene("GameClearScene");
    }

    public bool IsAlreadyPurchased(ProductData product)
    {
        return purchasedProducts.Contains(product);
    }

    public void RegisterPurchased(ProductData product)
    {
        if (!purchasedProducts.Contains(product))
            purchasedProducts.Add(product);
    }

    public void OnPurchase(ProductData product)
    {
        checklistUI?.MarkAsPurchased(product);
    }

    public void TriggerGameOver(string reason)
    {
        PlayerPrefs.SetString("GameOverReason", reason);
        SceneManager.LoadScene("GameOverScene");
    }

    public void ForceAddProductToCurrentPage(ProductData product)
    {
        if (product == null) return;

        int footerIndex = footerArea.GetSiblingIndex();

        var item = Instantiate(productPrefab, contentParent);
        item.transform.SetSiblingIndex(footerIndex);

        var ui = item.GetComponent<ProductItemUI>();
        if (ui == null)
        {
            Destroy(item);
            return;
        }

        ui.SetData(product);
        currentItems.Add(ui);
    }
}