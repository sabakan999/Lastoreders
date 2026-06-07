using UnityEngine;
using DG.Tweening;

public class PurchaseFailPopupUI : MonoBehaviour
{
    public RectTransform popupRoot;

    [Header("アニメーション設定")]
    public float slideDistance = 120f;
    public float slideDuration = 0.4f;
    public float stayTime = 1.5f;

    Vector2 hiddenPos;
    Vector2 shownPos;
    Tween currentTween;

    void Awake()
    {
        shownPos = popupRoot.anchoredPosition;
        hiddenPos = shownPos + Vector2.up * slideDistance;

        popupRoot.anchoredPosition = hiddenPos;
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        currentTween?.Kill();

        popupRoot.anchoredPosition = hiddenPos;

        currentTween = popupRoot
            .DOAnchorPos(shownPos, slideDuration)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                DOVirtual.DelayedCall(stayTime, Hide);
            });
    }

    void Hide()
    {
        currentTween?.Kill();

        currentTween = popupRoot
            .DOAnchorPos(hiddenPos, slideDuration)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}
