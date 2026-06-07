using UnityEngine;

/// <summary>
/// ゲームオーバー時の原因を他シーンへ渡すための簡易クラス
/// </summary>
public static class GameOverInfo
{
    public static string reason = "不明な原因";

    public static void SetReason(string newReason)
    {
        reason = newReason;
        Debug.Log($"[GameOverInfo] 理由セット: {reason}");
    }
}
