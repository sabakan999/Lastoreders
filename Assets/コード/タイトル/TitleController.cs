using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class TitleController : MonoBehaviour
{
    [Header("遷移設定")]
    public string nextSceneName = "StoryScene";
    public float fadeDuration = 1.0f;

    [Header("UI")]
    public Image fadeImage;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip clickSE;

    private bool isClicked = false;

    void Start()
    {
        // フェード初期化
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
    }

    // クリックされたら呼ぶ
    public void OnTitleClicked()
    {
        if (isClicked) return;
        isClicked = true;

        // 効果音再生
        if (audioSource != null && clickSE != null)
        {
            audioSource.PlayOneShot(clickSE);
        }

        StartCoroutine(FadeOutAndLoad());
    }

    IEnumerator FadeOutAndLoad()
    {
        float t = 0f;
        Color c = fadeImage.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
