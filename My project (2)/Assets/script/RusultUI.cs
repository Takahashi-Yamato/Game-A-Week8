using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    public Text timeText; // 生存時間表示用

    void Start()
    {
        // 生存時間を表示
        float survived = GameManager.instance.GetSurvivalTime();
        timeText.text = "TIME: " + survived.ToString("F2");
    }

    // ボタンに紐付ける関数
    public void OnRetryButton()
    {
        // GameManager をリセットしてゲームシーンに戻る
        ResetGameManager();

        // ゲームシーン名を指定
        SceneManager.LoadScene("SampleScene");
    }

    void ResetGameManager()
    {
        // 必要に応じて生存時間をリセット
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetGame();
        }
    }
}
