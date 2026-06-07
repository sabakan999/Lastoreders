using UnityEngine;
using UnityEngine.UI;

public class Glitch_CursorChaser : GlitchEffectBase
{
    [Header("追いかけてくるImage")]
    public RectTransform chaserImage;

    [Header("仮想カーソル（あれば優先）")]
    public RectTransform virtualCursor;

    [Header("追尾速度（大きいほど速い）")]
    public float followSpeed = 3f;

    [Header("接触判定距離（px）")]
    public float contactDistance = 40f;

    [Header("接触猶予時間（秒）")]
    public float killTime = 3f;

    private float contactTimer = 0f;
    private bool active = false;

    private Canvas canvas;
    private ShoppingPageManager currentPage;

    public override void Activate(ShoppingPageManager page)
    {
        Debug.Log("🌀 カーソル追跡異変 発動");

        if (chaserImage == null)
        {
            Debug.LogWarning("🌀 chaserImage が設定されていません");
            return;
        }

        canvas = chaserImage.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("🌀 Canvas が見つかりません");
            return;
        }

        currentPage = page;
        contactTimer = 0f;
        active = true;

        chaserImage.gameObject.SetActive(true);

        // 初期位置：画面左下
        chaserImage.anchoredPosition =
            new Vector2(-canvas.pixelRect.width / 2, -canvas.pixelRect.height / 2);
    }

    void Update()
    {
        if (!active || currentPage == null) return;

        Vector2 targetScreenPos;

        // ★ 仮想カーソル優先
        if (virtualCursor != null && virtualCursor.gameObject.activeInHierarchy)
        {
            targetScreenPos = virtualCursor.position;
        }
        else
        {
            targetScreenPos = Input.mousePosition;
        }

        // Screen → Canvasローカル
        Vector2 targetLocalPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            targetScreenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out targetLocalPos
        );

        // 追尾
        chaserImage.anchoredPosition = Vector2.Lerp(
            chaserImage.anchoredPosition,
            targetLocalPos,
            Time.deltaTime * followSpeed
        );

        // 距離チェック
        float distance = Vector2.Distance(chaserImage.anchoredPosition, targetLocalPos);

        if (distance <= contactDistance)
        {
            contactTimer += Time.deltaTime;

            if (contactTimer >= killTime)
            {
                TriggerGameOver();
            }
        }
        else
        {
            contactTimer = 0f;
        }
    }

    void TriggerGameOver()
    {
        Debug.Log("💀 カーソルに捕まったためゲームオーバー");

        active = false;

        currentPage.TriggerGameOver("何者かに捕まった……");
    }

    public override void Clear(ShoppingPageManager page)
    {
        Debug.Log("🌀 カーソル追跡異変 解除");

        active = false;
        contactTimer = 0f;
        currentPage = null;

        if (chaserImage != null)
            chaserImage.gameObject.SetActive(false);
    }
}