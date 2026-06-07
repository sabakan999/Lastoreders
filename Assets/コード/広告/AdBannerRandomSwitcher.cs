using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AdBannerRandomSwitcher : MonoBehaviour
{
    [Header("表示先")]
    public Image adImage;

    [Header("通常広告素材")]
    public Sprite[] adSprites;

    [Header("★ 不気味広告素材")]
    public Sprite[] creepySprites;

    [Header("★ NoImage 用スプライト")]
    public Sprite noImageSprite;

    [Header("切替設定")]
    public float changeInterval = 2.5f;

    private int lastIndex = -1;
    private Coroutine changeLoopCoroutine;

    // =========================
    // ★ 異変状態
    // =========================
    private bool isGlitched = false;
    private bool creepyMixed = false;
    private bool isNoImage = false;

    // 元の広告リスト保持
    private Sprite[] originalAdSprites;

    // =========================
    // Unity Lifecycle
    // =========================

    void Awake()
    {
        CacheOriginalSpritesIfNeeded();
    }

    void OnEnable()
    {
        CacheOriginalSpritesIfNeeded();

        if (adSprites == null || adSprites.Length == 0 || adImage == null) return;

        if (isNoImage)
        {
            adImage.sprite = noImageSprite;
            return;
        }

        if (isGlitched && !creepyMixed)
        {
            MixCreepySprites();
        }

        ChangeAd();

        if (changeLoopCoroutine == null)
        {
            changeLoopCoroutine = StartCoroutine(ChangeLoop());
        }
    }

    void OnDisable()
    {
        if (changeLoopCoroutine != null)
        {
            StopCoroutine(changeLoopCoroutine);
            changeLoopCoroutine = null;
        }
    }

    // =========================
    // 広告切替
    // =========================

    IEnumerator ChangeLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(changeInterval);
            ChangeAd();
        }
    }

    void ChangeAd()
    {
        if (adSprites == null || adSprites.Length == 0 || adImage == null) return;

        int index;
        do
        {
            index = Random.Range(0, adSprites.Length);
        }
        while (adSprites.Length > 1 && index == lastIndex);

        lastIndex = index;
        adImage.sprite = adSprites[index];
    }

    // =========================
    // ★ 不気味広告 異変
    // =========================

    public void ActivateGlitch()
    {
        isGlitched = true;

        if (isNoImage) return;

        CacheOriginalSpritesIfNeeded();

        if (!creepyMixed)
        {
            MixCreepySprites();
        }
    }

    public void DeactivateGlitch()
    {
        isGlitched = false;
        creepyMixed = false;

        if (isNoImage) return;

        if (originalAdSprites == null || originalAdSprites.Length == 0) return;

        adSprites = (Sprite[])originalAdSprites.Clone();
        lastIndex = -1;
    }

    void MixCreepySprites()
    {
        if (creepySprites == null || creepySprites.Length == 0) return;
        if (adSprites == null) return;

        var list = new List<Sprite>(adSprites);

        foreach (var creepy in creepySprites)
        {
            if (creepy != null && !list.Contains(creepy))
            {
                list.Add(creepy);
            }
        }

        adSprites = list.ToArray();
        creepyMixed = true;
    }

    // =========================
    // ★ NoImage 異変
    // =========================

    public void ActivateNoImage()
    {
        if (isNoImage || noImageSprite == null) return;

        CacheOriginalSpritesIfNeeded();

        isNoImage = true;

        adSprites = new Sprite[] { noImageSprite };

        if (adImage != null)
        {
            adImage.sprite = noImageSprite;
        }
    }

    public void DeactivateNoImage()
    {
        if (!isNoImage) return;

        isNoImage = false;
        creepyMixed = false;

        if (originalAdSprites == null || originalAdSprites.Length == 0)
        {
            Debug.LogWarning("[AdBannerRandomSwitcher] originalAdSprites が null。復元をスキップ");
            return;
        }

        adSprites = (Sprite[])originalAdSprites.Clone();

        if (isGlitched)
        {
            MixCreepySprites();
        }

        ChangeAd();
    }

    // =========================
    // ★ Utility
    // =========================

    void CacheOriginalSpritesIfNeeded()
    {
        if (originalAdSprites == null && adSprites != null && adSprites.Length > 0)
        {
            originalAdSprites = (Sprite[])adSprites.Clone();
        }
    }
}
