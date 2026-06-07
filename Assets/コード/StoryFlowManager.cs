using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleFlowManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject warningPanel;
    public GameObject storyPanel;

    [Header("UI")]
    public Text warningText;
    public Text storyText;
    public Image fadeImage;

    [Header("Story Background")]
    public Image storyBackground;
    public float zoomTime = 2f;
    public float zoomScale = 1.1f;
    public Color darkColor = new Color(0.6f, 0.6f, 0.6f, 1f);
    public Color normalColor = Color.white;

    [Header("Story")]
    [TextArea]
    public string[] storyLines;

    [Header("Settings")]
    public float warningTime = 3f;
    public float fadeTime = 1f;
    public float storyFadeTime = 1f;
    public float skipHoldTime = 1.5f;
    public string nextSceneName = "MainScene";

    int currentLine = 0;
    bool waitingForClick = false;
    bool storyFinished = false;
    bool endingPlaying = false;

    float holdTimer = 0f;
    bool isSkipping = false;

    Vector3 bgStartScale;

    void Start()
    {
        storyPanel.SetActive(false);
        warningPanel.SetActive(true);

        fadeImage.color = new Color(0, 0, 0, 1);

        bgStartScale = storyBackground.rectTransform.localScale;
        storyBackground.color = darkColor;

        StartCoroutine(MainFlow());
    }

    void Update()
    {
        // 長押しスキップ（マウスでもパッドでも動く）
        if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Joystick1Button0))
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= skipHoldTime && !isSkipping)
            {
                isSkipping = true;
                SkipAll();
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    // 画面クリック（透明ボタンから呼ばれる）
    public void OnScreenClicked()
    {
        if (!waitingForClick) return;

        waitingForClick = false;

        if (storyFinished && !endingPlaying)
        {
            StartCoroutine(PlayEndingEffect());
        }
        else if (!storyFinished)
        {
            StartCoroutine(ShowNextLine());
        }
    }

    IEnumerator MainFlow()
    {
        // フェードイン
        yield return Fade(1, 0);

        // 警告表示
        yield return new WaitForSeconds(warningTime);

        // 警告フェードアウト
        yield return Fade(0, 1);
        warningPanel.SetActive(false);

        // ストーリー開始
        storyPanel.SetActive(true);
        yield return Fade(1, 0);

        currentLine = 0;
        StartCoroutine(ShowNextLine());
    }

    IEnumerator ShowNextLine()
    {
        if (currentLine >= storyLines.Length)
        {
            storyFinished = true;
            waitingForClick = true;
            yield break;
        }

        storyText.text = storyLines[currentLine];
        storyText.color = new Color(1, 1, 1, 0);

        float t = 0;
        while (t < storyFadeTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(0, 1, t / storyFadeTime);
            storyText.color = new Color(1, 1, 1, a);
            yield return null;
        }

        currentLine++;
        waitingForClick = true;
    }

    IEnumerator PlayEndingEffect()
    {
        endingPlaying = true;

        float t = 0;
        Color textColor = storyText.color;

        while (t < 0.5f)
        {
            t += Time.deltaTime;
            storyText.color = new Color(1, 1, 1, Mathf.Lerp(textColor.a, 0, t / 0.5f));
            yield return null;
        }

        storyText.gameObject.SetActive(false);

        float time = 0;
        RectTransform bg = storyBackground.rectTransform;

        while (time < zoomTime)
        {
            time += Time.deltaTime;
            float rate = time / zoomTime;

            bg.localScale = Vector3.Lerp(bgStartScale, bgStartScale * zoomScale, rate);
            storyBackground.color = Color.Lerp(darkColor, normalColor, rate);

            yield return null;
        }

        SceneManager.LoadScene(nextSceneName);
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

    void SkipAll()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}