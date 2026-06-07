using UnityEngine;
using UnityEngine.UI;

public class UIButtonSE : MonoBehaviour
{
    [Header("Target Button（未指定なら同じオブジェクトのButtonを探す）")]
    public Button targetButton;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Settings")]
    public bool playOnClick = true;

    void Awake()
    {
        if (targetButton == null)
            targetButton = GetComponent<Button>();

        if (targetButton != null && playOnClick)
            targetButton.onClick.AddListener(PlaySE);
    }

    public void PlaySE()
    {
        if (audioSource == null) return;
        audioSource.Play();
    }
}
