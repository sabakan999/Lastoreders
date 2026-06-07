using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ErrorSpawner : MonoBehaviour
{
    public GameObject errorPrefab;
    public RectTransform canvasRect;

    [Header("出現範囲（座標指定）")]
    public float minX = -800f;
    public float maxX = 800f;
    public float minY = -450f;
    public float maxY = 450f;

    public float spawnInterval = 0.08f;
    public float duration = 2f;

    public string[] errorMessages =
    {
        "ERROR 404",
        "SYSTEM FAILURE",
        "ACCESS DENIED",
        "UNKNOWN EXCEPTION",
        "DATA CORRUPTED",
        "FATAL ERROR",
        "NULL REFERENCE",
        "STACK OVERFLOW"
    };

    [Header("音関連")]
    public AudioSource[] errorSounds; // 3つセット
    private int audioIndex = 0;

    public IEnumerator StartErrorSpam()
    {
        float timer = 0;

        while (timer < duration)
        {
            SpawnError();
            PlayErrorSound();

            timer += spawnInterval;
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnError()
    {
        GameObject obj = Instantiate(errorPrefab, transform);

        // 子のText取得（装飾込み対応）
        Text txt = obj.GetComponentInChildren<Text>(true);

        if (txt != null)
        {
            txt.text = errorMessages[Random.Range(0, errorMessages.Length)];
        }

        RectTransform rt = obj.GetComponent<RectTransform>();

        // 座標だけランダム
        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);
        rt.anchoredPosition = new Vector2(x, y);

        //プレハブの見た目をそのまま維持
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    void PlayErrorSound()
    {
        if (errorSounds == null || errorSounds.Length == 0) return;

        errorSounds[audioIndex].Play();

        audioIndex++;
        if (audioIndex >= errorSounds.Length)
            audioIndex = 0;
    }
}
