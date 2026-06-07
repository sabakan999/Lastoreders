using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    public GameObject brokenImage;
    public ErrorSpawner errorSpawner;
    public Image blackPanel;

    public float brokenStay = 2f;
    public float shutdownDelay = 0.2f; // 真っ黒になってから少しだけ間を置く
  public AudioSource shutdownSound;

    void Start()
    {
        brokenImage.SetActive(true);

        //透明
        blackPanel.color = new Color(0, 0, 0, 0);

        StartCoroutine(GameOverFlow());
    }

    IEnumerator GameOverFlow()
    {
        // ① 崩壊画像表示
        yield return new WaitForSeconds(brokenStay);

        // ② エラー乱発
        yield return StartCoroutine(errorSpawner.StartErrorSpam());

        // ③ 即シャットダウン
        ShutdownInstant();

        yield return new WaitForSeconds(shutdownDelay);

        SceneManager.LoadScene("Title");
    }

    void ShutdownInstant()
    {
        // ブツン音を鳴らすならここ
   if (shutdownSound != null)
            shutdownSound.Play(); //ブツン音

        // 即真っ黒
        blackPanel.color = Color.black;
    }
}
