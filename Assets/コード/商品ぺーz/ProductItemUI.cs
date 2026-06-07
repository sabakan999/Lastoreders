using UnityEngine;
using UnityEngine.UI;

public class ProductItemUI : MonoBehaviour
{
    [Header("UI参照")]
    public Image productImage;
    public Text nameText;
    public Text priceText;
    public Button detailButton;

    private ProductData productData;
    private Vector3 defaultImageScale;

    void Awake()
    {
        if (productImage != null)
        {
            defaultImageScale = productImage.rectTransform.localScale;
            
        }
        else
        {
            Debug.LogWarning("[ProductItemUI] Awake: productImage が未設定");
        }
    }

    public void SetData(ProductData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[ProductItemUI] SetData: data が null");
            return;
        }

        productData = data;
        
        nameText.text = data.productName;
        priceText.text = $"¥{data.price}";
        productImage.sprite = data.productImage;

        if (detailButton != null)
        {
            detailButton.onClick.RemoveAllListeners();
            detailButton.onClick.AddListener(() =>
            {
                if (productData == null)
                {
                    Debug.LogError("[ProductItemUI] 詳細ボタンクリック: productData が null!");
                    return;
                }

                Debug.Log($"[ProductItemUI] 詳細ボタンクリック: {productData.productName}");
                DetailPageManager.Instance.ShowDetail(productData);
            });
          
        }
        else
        {
            Debug.LogWarning("[ProductItemUI] detailButton が未設定です");
        }
    }

    // ▼ 異変演出関連
    public void SetNameGlitch()
    {
        string glitched = "";
        int len = Random.Range(3, 10);
        for (int i = 0; i < len; i++)
        {
            glitched += (char)Random.Range(33, 126);
        }
        nameText.text = glitched;
        Debug.Log($"[ProductItemUI] SetNameGlitch: '{productData?.productName}' → '{glitched}'");
    }

    public void SetImageDistortion()
    {
        if (productImage != null)
        {
            float x = Random.Range(0.7f, 1.3f);
            float y = Random.Range(0.7f, 1.3f);
            productImage.rectTransform.localScale = new Vector3(x, y, 1);
            Debug.Log($"[ProductItemUI] SetImageDistortion: scale=({x},{y})");
        }
        else
        {
           
        }
    }

    public void ResetGlitch()
    {
        if (productData != null)
        {
            nameText.text = productData.productName;
            productImage.rectTransform.localScale = defaultImageScale;
            
        }
        else
        {
            Debug.LogWarning("[ProductItemUI] ResetGlitch: productData が null");
        }
    }

    public Sprite GetAssignedProductSprite()
    {
        var sprite = productData != null ? productData.productImage : null;
       
        return sprite;
    }

    //DetailPageManager 側で差し替え判定に使うため
    public ProductData GetProductData()
    {
        return productData;
    }
}