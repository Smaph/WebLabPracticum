using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TweezerController : MonoBehaviour
{
    public Transform grabPoint;
    public float grabRadius = 0.5f;
    public float dropRadius = 0.5f;
    public float minY = 0.5f;

    public string[] allowedTags = { "Type1", "Type2", "Type3",  "Metal" };  // ✅ Разрешённые теги

    private Rigidbody rb;
    private GameObject grabbedObject;
    private bool isHeld = false;
    private Vector3 offset;
    private float zCoord;
    private bool justDropped = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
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
            // ✅ Проверка, имеет ли объект разрешённый тег
            foreach (string tag in allowedTags)
            {
                if (hit.CompareTag(tag))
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

                    return;
                }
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




























