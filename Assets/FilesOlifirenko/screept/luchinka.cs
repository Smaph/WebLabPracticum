using UnityEngine;

public class TorchController : MonoBehaviour
{
    [Header("Огонь")]
    public ParticleSystem firePrefab;       // Префаб огня
    public Transform fireAttachPoint;       // Точка для огня

    private ParticleSystem fireInstance;

    [Header("Перетаскивание")]
    private Camera mainCamera;
    private Vector3 offset;
    private float zCoord;
    private Vector3 startPosition;

    // Публичное свойство - проверяем состояние частиц
    public bool IsBurning => fireInstance != null && fireInstance.isPlaying;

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
        transform.position = startPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BunsenBurner"))
        {
            FireToggle burner = other.GetComponent<FireToggle>();
            if (burner != null && burner.IsOn && !IsBurning)
            {
                Ignite();
            }
        }

        if (other.CompareTag("Stakan") && IsBurning)
        {
            Extinguish();
        }
    }

    public void Ignite()
    {
        if (firePrefab != null && fireAttachPoint != null)
        {
            if (fireInstance == null)
            {
                fireInstance = Instantiate(firePrefab, fireAttachPoint.position, Quaternion.identity, fireAttachPoint);
                fireInstance.Play();
                Debug.Log($"🔥 Лучинка зажглась на объекте {gameObject.name}");
            }
        }
    }

    public void Extinguish()
    {
        if (fireInstance != null)
        {
            fireInstance.Stop();
            Destroy(fireInstance.gameObject, 2f);
            fireInstance = null;
            Debug.Log($"🧯 Лучинка потушена на объекте {gameObject.name}");
        }
    }
}




