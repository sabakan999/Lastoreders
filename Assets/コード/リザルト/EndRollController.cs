using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndingManager : MonoBehaviour
{
    [Header("UI")]
    public RectTransform scrollText;   // エンドロール全体
    public CanvasGroup blackPanel;     // ブラックアウト用パネル

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip finishSE;
    public AudioClip scrollBGM;

    [Header("Settings")]
    public float scrollSpeed = 80f;        //スクロール速度（1秒あたりの移動量）
    public float scrollDistance = 2000f;   //スクロール距離
    public float blackOutDuration = 1f;    // ブラックアウト時間

    private Vector2 startPos;
    private Vector2 endPos;

    void Start()
    {
        // 開始位置
        startPos = scrollText.anchoredPosition;

        // 終了位置
        endPos = startPos + new Vector2(0, scrollDistance);

        blackPanel.alpha = 0f;

        StartCoroutine(PlayEnding());
    }

    IEnumerator PlayEnding()
    {
        //スクロールBGM再生
        if (scrollBGM != null && audioSource != null)
        {
            audioSource.clip = scrollBGM;
            audioSource.loop = true;
            audioSource.Play();
        }

        float moved = 0f;

        //速度指定スクロール
        while (moved < scrollDistance)
        {
            float step = scrollSpeed * Time.deltaTime;
            scrollText.anchoredPosition += new Vector2(0, step);
            moved += step;
            yield return null;
        }

        //0.5秒「何も起きない時間」
        yield return new WaitForSeconds(0.5f);

        //ブラックアウト開始と同時にBGM停止
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        //SE再生
        if (finishSE != null && audioSource != null)
        {
            audioSource.PlayOneShot(finishSE);
        }

        //ブラックアウト
        float fadeTimer = 0f;
        while (fadeTimer < blackOutDuration)
        {
            fadeTimer += Time.deltaTime;
            blackPanel.alpha = fadeTimer / blackOutDuration;
            yield return null;
        }

        //タイトルへ戻る
        SceneManager.LoadScene("Title");
    }
}
