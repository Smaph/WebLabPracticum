using UnityEngine;

public class TorchController2 : MonoBehaviour
{
    [Header("Огонь")]
    public ParticleSystem firePrefab;       // Префаб огня
    public Transform fireAttachPoint;       // Точка на конце лучинки для огня

    private ParticleSystem fireInstance;
    private bool isBurning = false;

    [Header("Перетаскивание")]
    private Camera mainCamera;
    private Vector3 offset;
    private float zCoord;
    private Vector3 startPosition;

    public bool IsBurning => isBurning;

    private void Start()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;
    }

    private void OnMouseDown()
    {
        zCoord = mainCamera.WorldToScreenPoint(transform.position).z;
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        offset = transform.position - mainCamera.ScreenToWorldPoint(mousePoint);
    }

    private void OnMouseDrag()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        Vector3 newPos = mainCamera.ScreenToWorldPoint(mousePoint) + offset;
        transform.position = newPos;
    }

    private void OnMouseUp()
    {
        // При отпускании мыши тухнем
        Extinguish();

        // Можно вернуть лучинку на стартовую позицию, если нужно
        transform.position = startPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BunsenBurner"))
        {
            FireToggle burner = other.GetComponent<FireToggle>();
            if (burner != null && burner.IsOn && !isBurning)
            {
                Ignite();
            }
        }

        // Убираем тушение при входе в стакан
        // if (other.CompareTag("Stakan") && isBurning)
        // {
        //     Extinguish();
        // }
    }

    void Ignite()
    {
        if (firePrefab != null && fireAttachPoint != null)
        {
            fireInstance = Instantiate(firePrefab, fireAttachPoint.position, Quaternion.identity, fireAttachPoint);
            fireInstance.Play();
            isBurning = true;
        }
    }

    void Extinguish()
    {
        if (fireInstance != null)
        {
            fireInstance.Stop();
            Destroy(fireInstance.gameObject, 2f);
            fireInstance = null;
        }
        isBurning = false;
    }
}


