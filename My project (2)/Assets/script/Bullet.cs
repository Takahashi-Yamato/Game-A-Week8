using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5f;
    Vector2 direction;

    public void Init(Vector2 targetPos)
    {
        direction = (targetPos - (Vector2)transform.position).normalized;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewPos.x < -0.1f || viewPos.x > 1.1f ||
            viewPos.y < -0.1f || viewPos.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }


    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
