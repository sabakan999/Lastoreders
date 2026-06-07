using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AdBannerSlider : MonoBehaviour
{
    [Header("広告の場所")]
    public AdLocation adLocation;

    [Header("画像")]
    public Image currentImage;
    public Image nextImage;

    [Header("通常広告スプライト")]
    public Sprite[] adSprites;

    [Header("★ 不気味広告スプライト")]
    public Sprite[] creepySprites;

    [Header("★ NoImage 用スプライト")]
    public Sprite noImageSprite;

    [Header("設定")]
    public float slideDuration = 0.5f;
    public float interval = 3f;

    private int currentIndex = 0;
    private RectTransform currentRect;
    private RectTransform nextRect;
    private float width;

    private Coroutine slideLoopCoroutine;
    private Coroutine slideAnimCoroutine;

    // =========================
    // 異変状態
    // =========================

    private bool isGlitched = false;
    private bool creepyMixed = false;
    private bool isNoImage = false;

    private Sprite[] originalAdSprites;

    // =========================
    // 有効化
    // =========================

    void OnEnable()
    {
        if (adSprites == null || adSprites.Length == 0)
            return;

        currentRect = currentImage.rectTransform;
        nextRect = nextImage.rectTransform;
        width = currentRect.rect.width;

        InitializeSlider();

        if (slideLoopCoroutine == null)
            slideLoopCoroutine = StartCoroutine(SlideLoop());
    }

    void OnDisable()
    {
        if (slideLoopCoroutine != null)
        {
            StopCoroutine(slideLoopCoroutine);
            slideLoopCoroutine = null;
        }

        if (slideAnimCoroutine != null)
        {
            StopCoroutine(slideAnimCoroutine);
            slideAnimCoroutine = null;
        }
    }

    // =========================
    // ★ 完全初期化
    // =========================

    void InitializeSlider()
{
    if (currentRect == null)
        currentRect = currentImage.rectTransform;

    if (nextRect == null)
        nextRect = nextImage.rectTransform;

    if (slideAnimCoroutine != null)
    {
        StopCoroutine(slideAnimCoroutine);
        slideAnimCoroutine = null;
    }

    currentIndex = 0;

    if (adSprites.Length > 0)
        currentImage.sprite = adSprites[0];

    currentRect.anchoredPosition = Vector2.zero;
    nextRect.anchoredPosition = Vector2.zero;

    nextImage.gameObject.SetActive(false);
}

    // =========================
    // スライドループ
    // =========================

    IEnumerator SlideLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            if (adSprites.Length <= 1)
                continue;

            SlideToNext();

            yield return new WaitForSeconds(slideDuration);
        }
    }

    void SlideToNext()
    {
        currentIndex = (currentIndex + 1) % adSprites.Length;

        nextImage.sprite = adSprites[currentIndex];

        nextImage.gameObject.SetActive(true);
        nextRect.anchoredPosition = new Vector2(width, 0);

        slideAnimCoroutine = StartCoroutine(SlideAnimation());
    }

    IEnumerator SlideAnimation()
    {
        float time = 0f;

        while (time < slideDuration)
        {
            float t = time / slideDuration;

            currentRect.anchoredPosition =
                Vector2.Lerp(Vector2.zero, new Vector2(-width, 0), t);

            nextRect.anchoredPosition =
                Vector2.Lerp(new Vector2(width, 0), Vector2.zero, t);

            time += Time.deltaTime;

            yield return null;
        }

        currentRect.anchoredPosition = Vector2.zero;

        var temp = currentImage;
        currentImage = nextImage;
        nextImage = temp;

        currentRect = currentImage.rectTransform;
        nextRect = nextImage.rectTransform;

        nextImage.gameObject.SetActive(false);

        slideAnimCoroutine = null;
    }

    // =========================
    // 不気味広告異変
    // =========================

    public void ActivateGlitch()
    {
        if (isGlitched) return;

        isGlitched = true;

        if (originalAdSprites == null)
            originalAdSprites = adSprites;

        if (!creepyMixed && !isNoImage)
            MixCreepySprites();

        InitializeSlider();
    }

    public void DeactivateGlitch()
    {
        if (!isGlitched) return;

        isGlitched = false;
        creepyMixed = false;

        if (!isNoImage && originalAdSprites != null)
        {
            adSprites = originalAdSprites;
            originalAdSprites = null;
        }

        InitializeSlider();
    }

    void MixCreepySprites()
    {
        if (creepySprites == null || creepySprites.Length == 0)
            return;

        var list = new List<Sprite>(adSprites);

        foreach (var creepy in creepySprites)
        {
            if (creepy != null && !list.Contains(creepy))
                list.Add(creepy);
        }

        adSprites = list.ToArray();

        creepyMixed = true;
    }

    // =========================
    // NoImage異変
    // =========================

    public void ActivateNoImage()
    {
        if (isNoImage || noImageSprite == null)
            return;

        isNoImage = true;

        if (originalAdSprites == null)
            originalAdSprites = adSprites;

        adSprites = new Sprite[] { noImageSprite };

        InitializeSlider();
    }

    public void DeactivateNoImage()
    {
        if (!isNoImage) return;

        isNoImage = false;
        creepyMixed = false;

        adSprites = originalAdSprites;
        originalAdSprites = null;

        if (isGlitched)
            MixCreepySprites();

        InitializeSlider();
    }
}