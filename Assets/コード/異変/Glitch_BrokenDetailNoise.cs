using UnityEngine;
using UnityEngine.SceneManagement;

public class BrokenDetailAnomaly : MonoBehaviour
{
    [Header("商品一覧")]
    public ProductData[] productList;

    [Header("ノイズ演出（URP Film Grain）")]
    public float startIntensity = 0.2f;
    public float maxIntensity = 0.9f;
    public float intensitySpeed = 0.5f;

    [Header("ゲームオーバー")]
    public float gameOverTime = 3f;

    private ProductData brokenProduct;
    private float openTimer;
    private bool isBrokenOpen;

    private FilmGrainController filmGrain;

    void Start()
    {
        // FilmGrainController を取得
        filmGrain = FindAnyObjectByType<FilmGrainController>();
        if (filmGrain == null)
        {
            Debug.LogWarning("[BrokenDetailAnomaly] FilmGrainController が見つかりません");
        }
        else
        {
            filmGrain.DisableNoise();
        }

        // 壊れた商品を決定
        brokenProduct = productList[Random.Range(0, productList.Length)];
        Debug.Log($"[Anomaly] 壊れた商品決定: {brokenProduct.productName}");
    }

    void Update()
    {
        if (!isBrokenOpen || filmGrain == null) return;

        openTimer += Time.deltaTime;

        // ノイズを徐々に悪化させる
        float t = Mathf.Clamp01(openTimer * intensitySpeed);
        float intensity = Mathf.Lerp(startIntensity, maxIntensity, t);
        filmGrain.EnableNoise(intensity);

        if (openTimer >= gameOverTime)
        {
            TriggerGameOver("壊れた詳細ページを見続けた");
        }
    }

    public void OnDetailOpened(ProductData product)
    {
        if (product != brokenProduct) return;

        Debug.Log("[Anomaly] 壊れた詳細ページを開いた");

        isBrokenOpen = true;
        openTimer = 0f;

        filmGrain?.EnableNoise(startIntensity);
    }

    public void OnDetailClosed()
    {
        isBrokenOpen = false;
        openTimer = 0f;

        filmGrain?.DisableNoise();
    }

    void TriggerGameOver(string reason)
    {
        Debug.Log($"[Anomaly] 💀 ゲームオーバー: {reason}");
        PlayerPrefs.SetString("GameOverReason", reason);
        SceneManager.LoadScene("GameOverScene");
    }
}
