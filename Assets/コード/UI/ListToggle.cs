using UnityEngine;

public class ListToggle : MonoBehaviour
{
    [Header("UI")]
    public GameObject scrollView;   // ScrollView全体
    public GameObject openButton;   // （収納時に表示）
    public GameObject closeButton;  // （展開時に表示）

    private bool isOpen = false; // 初期は収納

    void Start()
    {
        // ゲーム開始時に収納状態にする
        isOpen = false;
        UpdateView();
    }

    public void OpenList()
    {
        isOpen = true;
        UpdateView();
    }

    public void CloseList()
    {
        isOpen = false;
        UpdateView();
    }

    private void UpdateView()
    {
        scrollView.SetActive(isOpen);

        // ボタンはScrollView外
        closeButton.SetActive(isOpen);
        openButton.SetActive(!isOpen);
    }
}
