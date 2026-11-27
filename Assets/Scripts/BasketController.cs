using UnityEngine;

public class BasketController : MonoBehaviour
{
    [Header("九宮格範圍限制")]
    public float minX = -1.3f;
    public float maxX = 1.3f;
    public float minZ = -1.3f;
    public float maxZ = 1.3f;
    public float basketY = 0.35f;

    [Header("跟隨速度")]
    public float moveSpeed = 15f;

    private Camera mainCam;
    private Plane stagePlane;

    void Start()
    {
        mainCam = Camera.main;
        // 建立一個與九宮格同高度的水平面，用來接收滑鼠/觸控指到的位置
        stagePlane = new Plane(Vector3.up, new Vector3(0f, basketY, 0f));
    }

    void Update()
    {
        Vector2 pointerPos;
        bool hasPointer = false;

        // 支援手機觸控或滑鼠點擊/拖曳
        if (Input.touchCount > 0)
        {
            pointerPos = Input.GetTouch(0).position;
            hasPointer = true;
        }
        else if (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0))
        {
            pointerPos = Input.mousePosition;
            hasPointer = true;
        }
        else
        {
            pointerPos = Vector2.zero;
        }

        if (hasPointer && mainCam != null)
        {
            Ray ray = mainCam.ScreenPointToRay(pointerPos);
            if (stagePlane.Raycast(ray, out float enterDistance))
            {
                Vector3 hitPoint = ray.GetPoint(enterDistance);
                float clampedX = Mathf.Clamp(hitPoint.x, minX, maxX);
                float clampedZ = Mathf.Clamp(hitPoint.z, minZ, maxZ);
                Vector3 targetPos = new Vector3(clampedX, basketY, clampedZ);

                transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        HandleCatch(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleCatch(collision.gameObject);
    }

    void HandleCatch(GameObject item)
    {
        if (item.CompareTag("Apple"))
        {
            Debug.Log("接到蘋果！");
            Destroy(item);
        }
        else if (item.CompareTag("Bomb"))
        {
            Debug.Log("接到炸彈！");
            Destroy(item);
        }
    }

    public void ReceiveItem(GameObject item)
{
    if (item == null) return;
    if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver) return;

    if (item.CompareTag("Apple"))
    {
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.CatchApple();
        }
        Debug.Log("接到蘋果！+10");
        Destroy(item);
    }
    else if (item.CompareTag("Bomb"))
    {
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.CatchBomb();
        }
        Debug.Log("接到炸彈！扣分");
        Destroy(item);
    }
}
    
}
