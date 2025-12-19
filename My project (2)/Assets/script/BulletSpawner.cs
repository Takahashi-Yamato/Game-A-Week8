using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    // 発射（隕石・弾）プレハブ
    public GameObject bulletPrefab;

    // プレイヤーのTransform（狙う対象）
    public Transform player;

    [Header("スポーン間隔設定")]
    public float initialSpawnInterval = 1.5f; // ゲーム開始時のスポーン間隔
    public float minSpawnInterval = 0.3f;     // 最短スポーン間隔
    public float decreaseRate = 0.01f;        // 1秒あたりに短くなる量

    // 現在のスポーン間隔
    private float spawnInterval;

    // 次のスポーンまでのタイマー
    private float timer;

    // メインカメラ
    Camera cam;

    void Start()
    {
        // メインカメラを取得
        cam = Camera.main;

        // スポーン間隔を初期値に設定
        spawnInterval = initialSpawnInterval;

        // タイマー初期化
        timer = 0f;
    }

    void Update()
    {
        // 経過時間を加算
        timer += Time.deltaTime;

        // 時間経過でスポーン間隔を少しずつ短くする
        spawnInterval -= decreaseRate * Time.deltaTime;

        // 最短間隔より小さくならないよう制限
        spawnInterval = Mathf.Max(spawnInterval, minSpawnInterval);

        // 一定時間経過したらスポーン
        if (timer >= spawnInterval)
        {
            SpawnBullet();
            timer = 0f;
        }
    }

    // 弾（隕石）を生成する処理
    void SpawnBullet()
    {
        // 画面外のランダム位置を取得
        Vector2 spawnPos = GetRandomOutsidePosition();

        // 弾を生成
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        // プレイヤーの現在位置を渡して発射方向を決定
        bullet.GetComponent<Bullet>().Init(player.position);
    }

    // 画面外（左・右・上）のランダム位置を返す
    // ※ 下からはスポーンしない
    Vector2 GetRandomOutsidePosition()
    {
        // カメラの表示範囲（縦・横）
        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        // 左・右・上の3方向のみ（0～2）
        int side = Random.Range(0, 3);

        switch (side)
        {
            case 0:
                // 左側の画面外
                return new Vector2(
                    -width - 1f,
                    Random.Range(-height, height)
                );

            case 1:
                // 右側の画面外
                return new Vector2(
                    width + 1f,
                    Random.Range(-height, height)
                );

            default:
                // 上側の画面外
                return new Vector2(
                    Random.Range(-width, width),
                    height + 1f
                );
        }
    }
}
