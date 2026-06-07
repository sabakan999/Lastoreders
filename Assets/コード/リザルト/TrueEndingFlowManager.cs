using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class EndingLine
{
    [TextArea]
    public string text;

    [Header("背景変更")]
    public Sprite backgroundSprite;

    [Header("テキストカラー")]
    public Color textColor = Color.white;

    [Header("効果音")]
    public AudioClip se;

    [Header("演出タイミング（秒）")]
    public float delayBeforeShow = 0f;
}

public class TrueEndingFlowManager : MonoBehaviour
{
    [Header("UI")]
    public Text storyText;
    public Image backgroundImage;
    public Image fadeImage;

    [Header("Audio")]
    public AudioSource seSource;

    [Header("演出データ")]
    public EndingLine[] lines;

    [Header("設定")]
    public float textFadeTime = 1f;
    public float fadeTime = 1f;
    public string nextSceneName = "TitleScene";

    private int currentIndex = 0;
    private bool waitingForClick = false;

    void Start()
    {
        fadeImage.color = new Color(0, 0, 0, 1);
        StartCoroutine(MainFlow());
    }

    void Update()
    {
        if (waitingForClick && Input.GetMouseButtonDown(0))
        {
            waitingForClick = false;
            StartCoroutine(ShowNext());
        }
    }

    IEnumerator MainFlow()
    {
        yield return Fade(1, 0);
        yield return ShowNext();
    }

    IEnumerator ShowNext()
    {
        if (currentIndex >= lines.Length)
        {
            yield return Fade(0, 1);
            SceneManager.LoadScene(nextSceneName);
            yield break;
        }

        EndingLine line = lines[currentIndex];

        if (line.delayBeforeShow > 0f)
            yield return new WaitForSeconds(line.delayBeforeShow);

        if (line.backgroundSprite != null)
            backgroundImage.sprite = line.backgroundSprite;

        // 効果音
        if (line.se != null && seSource != null)
            seSource.PlayOneShot(line.se);

        // テキスト表示（色対応）
        storyText.text = line.text;
        storyText.color = new Color(
            line.textColor.r,
            line.textColor.g,
            line.textColor.b,
            0
        );

        float t = 0;
        while (t < textFadeTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(0, 1, t / textFadeTime);

            storyText.color = new Color(
                line.textColor.r,
                line.textColor.g,
                line.textColor.b,
                a
            );

            yield return null;
        }

        currentIndex++;
        waitingForClick = true;
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / fadeTime);
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }
    }

    // ===== 追加部分 =====
    public void UIButtonClick()
    {
        if (!waitingForClick) return;

        waitingForClick = false;
        StartCoroutine(ShowNext());
    }
}