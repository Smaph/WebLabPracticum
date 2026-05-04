using UnityEngine;

public class PipetteController : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool isHeld = false;
    private bool isFrozen = false;
    private Vector3 offset;
    private float zCoord;

    // Новое: точка крепления для частиц на конце пипетки
    public Transform particleSpawnPoint;

    // Префаб эффекта частиц
    public GameObject particleEffectPrefab;

    private GameObject currentParticleEffect;

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        // Если есть префаб и точка — создаём частицы в начале и делаем их дочерними
        if (particleEffectPrefab != null && particleSpawnPoint != null)
        {
            currentParticleEffect = Instantiate(particleEffectPrefab, particleSpawnPoint.position, Quaternion.identity, particleSpawnPoint);
            currentParticleEffect.SetActive(false); // по умолчанию выключены
        }
    }

    void OnMouseDown()
    {
        if (isFrozen) return;

        zCoord = Camera.main.WorldToScreenPoint(transform.position).z;
        offset = transform.position - GetMouseWorldPos();
        isHeld = true;

        // Включаем частицы, когда начинаем держать пипетку
        if (currentParticleEffect != null)
            currentParticleEffect.SetActive(true);
    }

    void OnMouseDrag()
    {
        if (isHeld && !isFrozen)
        {
            Vector3 targetPos = GetMouseWorldPos() + offset;
            transform.position = targetPos;
        }
    }

    void OnMouseUp()
    {
        if (!isFrozen)
        {
            transform.position = initialPosition;
            transform.rotation = initialRotation;
            isHeld = false;

            // Выключаем частицы при отпускании, если нужно
            if (currentParticleEffect != null)
                currentParticleEffect.SetActive(false);
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isFrozen && other.CompareTag("Prob"))
        {
            Debug.Log($"🧪 Пипетка {name} пересекла пробирку {other.name}");

            // Телепорт назад и заморозка
            SendBackAndFreeze();

            // Частицы отключаем (если надо)
            if (currentParticleEffect != null)
                currentParticleEffect.SetActive(false);
        }
    }

    // Метод, вызываемый из пробирки для телепорта и заморозки пипетки
    public void SendBackAndFreeze()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        isHeld = false;
        isFrozen = true;

        // Частицы отключаем при заморозке
        if (currentParticleEffect != null)
            currentParticleEffect.SetActive(false);
    }
}



