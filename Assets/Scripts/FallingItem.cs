using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [Header("掉落設定")]
    public float fallSpeed = 4f;
    public float destroyY = -3f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = new Vector3(0f, -fallSpeed, 0f);
        }
    }

    void Update()
    {
        if (rb == null || rb.isKinematic)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        BasketController basket = other.GetComponentInParent<BasketController>();
        if (basket != null)
        {
            basket.ReceiveItem(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        BasketController basket = collision.gameObject.GetComponentInParent<BasketController>();
        if (basket != null)
        {
            basket.ReceiveItem(gameObject);
        }
    }
}