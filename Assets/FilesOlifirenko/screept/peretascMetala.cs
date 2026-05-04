using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MetalDrag : MonoBehaviour
{
    private Camera cam;
    private Rigidbody rb;
    private Vector3 offset;
    private float zCoord;
    private bool dragging = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    void OnMouseDown()
    {
        zCoord = cam.WorldToScreenPoint(transform.position).z;
        offset = transform.position - GetMouseWorldPos();
        dragging = true;
    }

    void OnMouseDrag()
    {
        if (dragging)
        {
            Vector3 targetPos = GetMouseWorldPos() + offset;
            targetPos.y = 6.0f; // например, 1 единица над землёй — подбери под свою сцену
            rb.MovePosition(targetPos);
        }
    }

    void OnMouseUp()
    {
        dragging = false;

        // Проверяем, под каким объектом мышь
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("PetriDish"))
            {
                // Успешно помещено
                rb.isKinematic = true;
                rb.useGravity = false;
            }
            else
            {
                // Падает, если не попал
                rb.isKinematic = false;
                rb.useGravity = true;
            }
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        return cam.ScreenToWorldPoint(mousePoint);
    }
}

