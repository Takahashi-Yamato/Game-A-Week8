using System.Collections;
using UnityEngine;

#region スライム用スプライトセット
// 1体分のスライム素材をまとめるクラス
[System.Serializable]
public class SlimeSpriteSet
{
    public Sprite moveSprite1; // 移動アニメ1
    public Sprite moveSprite2; // 移動アニメ2
    public Sprite landSprite;  // 落下中
    public Sprite jumpSprite;  // ジャンプ
}
#endregion

public class SlimeController : MonoBehaviour
{
    // ===== 移動 =====
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    // ===== 通り抜け床 =====
    public float dropTime = 0.2f;

    // ===== HP =====
    public int maxHP = 3;
    public float invincibleTime = 1f;

    // ===== スライム素材（ここが追加ポイント）=====
    [Header("スライム素材切り替え")]
    public SlimeSpriteSet[] slimeSprites; // 複数のスライム素材
    public float changeInterval = 20f;    // 何秒ごとに切り替えるか

    int currentSlimeIndex = 0; // 今使っているスライム番号
    float slimeTimer = 0f;     // 経過時間

    // ===== 現在使用中のスプライト =====
    Sprite moveSprite1;
    Sprite moveSprite2;
    Sprite landSprite;
    Sprite jumpSprite;

    // ===== コンポーネント =====
    Rigidbody2D rb;
    SpriteRenderer sr;
    Collider2D col;

    // ===== 状態 =====
    bool isGrounded;
    bool isDropping;
    public bool isDead { get; private set; }
    bool isInvincible;

    Collider2D currentOneWayGround;

    bool isMoveSprite1 = true;
    float moveAnimTimer;

    Vector3 baseScale;
    int currentHP;

    void Start()
    {
        // コンポーネント取得
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        // サイズ設定
        baseScale = new Vector3(0.15f, 0.15f, 1f);
        transform.localScale = baseScale;

        // HP初期化
        currentHP = maxHP;

        // 最初のスライム素材を適用（青スライム）
        ApplySlimeSprite(0);
    }

    void Update()
    {
        if (isDead) return;

        Move();
        Jump();
        DropDown();
        UpdateSprite();

        // ★ 時間経過でスライムを切り替える
        UpdateSlimeChange();
    }

    // ===== スライム素材切り替え処理 =====
   void UpdateSlimeChange()
    {
        // element が 2個以上ないと意味がない
        if (slimeSprites.Length <= 1) return;

        slimeTimer += Time.deltaTime;

        if (slimeTimer >= changeInterval)
        {
            slimeTimer = 0f;

            int nextIndex;

            // ★ 0番を除外してランダム（1～最後）
            do
            {
                nextIndex = Random.Range(1, slimeSprites.Length);
            }
            while (nextIndex == currentSlimeIndex);

            currentSlimeIndex = nextIndex;
            ApplySlimeSprite(currentSlimeIndex);
        }
    }


    // 指定された番号のスライム素材を適用
    void ApplySlimeSprite(int index)
    {
        SlimeSpriteSet set = slimeSprites[index];

        moveSprite1 = set.moveSprite1;
        moveSprite2 = set.moveSprite2;
        landSprite = set.landSprite;
        jumpSprite = set.jumpSprite;
    }

    // ===== 移動 =====
    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        if (moveX != 0)
        {
            transform.localScale = new Vector3(
                baseScale.x * Mathf.Sign(moveX),
                baseScale.y,
                baseScale.z
            );
        }

        if (moveX != 0 && isGrounded)
        {
            moveAnimTimer += Time.deltaTime;
            if (moveAnimTimer >= 0.2f)
            {
                isMoveSprite1 = !isMoveSprite1;
                moveAnimTimer = 0f;
            }
        }
        else
        {
            moveAnimTimer = 0f;
        }
    }

    // ===== ジャンプ =====
    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isDropping)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    // ===== 下に落ちる =====
    void DropDown()
    {
        if (Input.GetKeyDown(KeyCode.S) &&
            isGrounded &&
            currentOneWayGround != null &&
            !isDropping)
        {
            StartCoroutine(DropCoroutine());
        }
    }

    IEnumerator DropCoroutine()
    {
        isDropping = true;
        isGrounded = false;

        Collider2D target = currentOneWayGround;

        if (target != null)
            Physics2D.IgnoreCollision(col, target, true);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -1f);

        yield return new WaitForSeconds(dropTime);

        if (target != null)
            Physics2D.IgnoreCollision(col, target, false);

        isDropping = false;
    }

    // ===== ダメージ =====
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead || isInvincible) return;

        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }

    void TakeDamage(int dmg)
    {
        currentHP -= dmg;
        if (currentHP <= 0) Die();
        else StartCoroutine(InvincibleCoroutine());
    }

    IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;

        for (int i = 0; i < 6; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.1f);
            sr.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

        isInvincible = false;
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        sr.enabled = false;

        GameManager.instance.PlayerDead();
    }

    // ===== 着地判定 =====
    private void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D c in collision.contacts)
        {
            if (c.normal.y > 0.5f)
            {
                isGrounded = true;

                if (!isDropping && collision.gameObject.CompareTag("OneWayGround"))
                    currentOneWayGround = collision.collider;
                else if (collision.gameObject.CompareTag("Ground"))
                    currentOneWayGround = null;

                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (isDropping) return;

        if (collision.collider == currentOneWayGround)
            currentOneWayGround = null;

        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("OneWayGround"))
        {
            isGrounded = false;
        }
    }

    // ===== スプライト更新 =====
    void UpdateSprite()
    {
        if (rb.linearVelocity.y > 0.1f)
            sr.sprite = jumpSprite;
        else if (!isGrounded)
            sr.sprite = landSprite;
        else if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            sr.sprite = isMoveSprite1 ? moveSprite1 : moveSprite2;
    }

    // ===== 画面外制限 =====
    void LateUpdate()
    {
        ClampToScreen();
    }

    void ClampToScreen()
    {
        if (isDropping) return;

        Camera cam = Camera.main;

        Vector3 pos = transform.position;
        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        float halfWidth = col.bounds.extents.x;
        float halfHeight = col.bounds.extents.y;

        pos.x = Mathf.Clamp(pos.x, min.x + halfWidth, max.x - halfWidth);
        pos.y = Mathf.Min(pos.y, max.y - halfHeight);

        transform.position = pos;
    }
}
