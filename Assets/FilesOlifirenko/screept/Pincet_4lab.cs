using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TweezerController4 : MonoBehaviour
{
    public Transform grabPoint;
    public float grabRadius = 0.5f;
    public float dropRadius = 0.5f;
    public float minY = 0.5f;

    private Rigidbody rb;
    private GameObject grabbedObject;
    private bool isHeld = false;
    private Vector3 offset;
    private float zCoord;
    private bool justDropped = false;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Сохраняем изначальное положение пинцета
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void OnMouseDown()
    {
        zCoord = Camera.main.WorldToScreenPoint(transform.position).z;
        offset = transform.position - GetMouseWorldPos();
        isHeld = true;
        justDropped = false;
    }

    void OnMouseDrag()
    {
        if (!isHeld) return;

        Vector3 targetPos = GetMouseWorldPos() + offset;
        targetPos.y = Mathf.Max(targetPos.y, minY);
        rb.MovePosition(targetPos);

        if (grabbedObject == null && !justDropped)
        {
            TryGrabMetal();
        }
        else if (grabbedObject != null)
        {
            TryReleaseOverPetri();
        }
    }

    void OnMouseUp()
    {
        isHeld = false;
        justDropped = false;

        // Возвращаем пинцет в начальную позицию
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        Debug.Log("🔙 Пинцет возвращён на исходную позицию");
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void TryGrabMetal()
    {
        Collider[] hits = Physics.OverlapSphere(grabPoint.position, grabRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Metal"))
            {
                grabbedObject = hit.gameObject;
                grabbedObject.transform.SetParent(grabPoint);
                grabbedObject.transform.localPosition = Vector3.zero;
                grabbedObject.transform.localRotation = Quaternion.identity;

                if (grabbedObject.TryGetComponent(out Rigidbody metalRb))
                {
                    metalRb.isKinematic = true;
                    metalRb.useGravity = false;
                }

                break;
            }
        }
    }

    void TryReleaseOverPetri()
    {
        Collider[] hits = Physics.OverlapSphere(grabPoint.position, dropRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Petri"))
            {
                if (grabbedObject != null)
                {
                    grabbedObject.transform.SetParent(null);

                    if (grabbedObject.TryGetComponent(out Rigidbody metalRb))
                    {
                        metalRb.isKinematic = false;
                        metalRb.useGravity = true;
                    }

                    grabbedObject = null;
                    justDropped = true;
                }
                break;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Захват из стакана
        if (other.CompareTag("Stakan") && grabbedObject == null)
        {
            Collider[] hits = Physics.OverlapSphere(other.transform.position, 2f);
            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Metal"))
                {
                    grabbedObject = hit.gameObject;
                    grabbedObject.transform.SetParent(grabPoint);
                    grabbedObject.transform.localPosition = Vector3.zero;
                    grabbedObject.transform.localRotation = Quaternion.identity;

                    if (grabbedObject.TryGetComponent(out Rigidbody rbMetal))
                    {
                        rbMetal.isKinematic = true;
                        rbMetal.useGravity = false;
                    }

                    Debug.Log("🔗 Металл из стакана поднят пинцетом");
                    break;
                }
            }
        }

        // Перемещение в пробирку
        if (other.CompareTag("Prob") && grabbedObject != null)
        {
            Transform targetPoint = other.transform.Find("metalTarget");
            if (targetPoint != null)
            {
                grabbedObject.transform.SetParent(other.transform);
                grabbedObject.transform.position = targetPoint.position;
                grabbedObject.transform.rotation = targetPoint.rotation;

                if (grabbedObject.TryGetComponent(out Rigidbody rbMetal))
                {
                    rbMetal.isKinematic = true;
                    rbMetal.useGravity = false;
                }

                Debug.Log("✅ Металл перемещён в пробирку на позицию metalTarget");
                grabbedObject = null;
                justDropped = true;
            }
            else
            {
                Debug.LogWarning("❌ В пробирке не найден metalTarget!");
            }
        }
    }

    void OnDrawGizmos()
    {
        if (grabPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(grabPoint.position, grabRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(grabPoint.position, dropRadius);
        }
    }
}


