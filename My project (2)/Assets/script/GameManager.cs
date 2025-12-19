using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private float survivalTime = 0f; // 生存時間

    void Awake()
    {
        // シングルトン化
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // 死んでいなければ時間をカウント
        if (!IsPlayerDead())
        {
            survivalTime += Time.deltaTime;
        }
    }

    public float GetSurvivalTime()
    {
        return survivalTime;
    }

    public void PlayerDead()
    {
        // ResultScene に遷移
        SceneManager.LoadScene("ResultScene");
    }

    private bool IsPlayerDead()
    {
        SlimeController slime = FindObjectOfType<SlimeController>();
        if (slime == null) return false;

        return slime.isDead; // isDead は public にするか、getter作る
    }
    public void ResetGame()
    {
        // 生存時間をリセット
        survivalTime = 0f;

        // 必要なら他のゲーム状態も初期化
    }

}
