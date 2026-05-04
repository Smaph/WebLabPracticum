using UnityEngine;

public class SmokeAndDestroy : MonoBehaviour
{
    public ValveController valveController;
    public ParticleSystem smokePrefab;

    public Material newMaterial;  // 🔄 Новый материал для стакана

    private bool metalInside = false;
    private bool smokeStarted = false;
    private GameObject metalObject;
    private MetalFireController metalFire;

    private float shrinkDuration = 2f;
    private float shrinkTimer = 0f;
    private Vector3 initialScale;

    private bool valveWasOpened = false;
    private bool valveWasClosedAfterOpen = false;
    private bool lastValveState = false;

    private Renderer cupRenderer;         // 🎯 Рендер стакана
    private bool materialChanged = false; // ✅ Проверка, чтобы не менять текстуру повторно
    private Material originalMaterial;    // 💾 Оригинальный материал

    private void Start()
    {
        cupRenderer = GetComponent<Renderer>();
        if (cupRenderer != null)
        {
            originalMaterial = cupRenderer.material;
        }
    }

    private void Update()
    {
        if (valveController != null)
        {
            if (valveController.isOpen && !lastValveState)
            {
                valveWasOpened = true;
                Debug.Log("🟢 Кран открыт");
            }
            else if (!valveController.isOpen && lastValveState && valveWasOpened)
            {
                valveWasClosedAfterOpen = true;
                Debug.Log("🔴 Кран закрыт после открытия");
            }

            lastValveState = valveController.isOpen;
        }

        if (smokeStarted && metalObject != null)
        {
            shrinkTimer += Time.deltaTime;
            float t = shrinkTimer / shrinkDuration;
            metalObject.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);

            if (t >= 1f)
            {
                Destroy(metalObject);
                smokeStarted = false;
                Debug.Log("💥 Металл полностью исчез");

                // ✨ Смена текстуры стакана
                if (cupRenderer != null && newMaterial != null && !materialChanged)
                {
                    cupRenderer.material = newMaterial;
                    materialChanged = true;
                    Debug.Log("🔁 Текстура стакана изменена");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Metal"))
        {
            metalObject = other.gameObject;
            metalFire = metalObject.GetComponent<MetalFireController>();

            if (metalFire != null && metalFire.isBurned && valveWasClosedAfterOpen && !smokeStarted)
            {
                metalInside = true;
                StartSmokeAndShrink();
            }
            else
            {
                if (!metalFire.isBurned) Debug.Log("⚠️ Металл не горит");
                if (!valveWasClosedAfterOpen) Debug.Log("⚠️ Кран не был закрыт после открытия");
            }
        }
    }

    void StartSmokeAndShrink()
    {
        Vector3 smokePosition = metalObject.transform.position + new Vector3(0, 1.1f, 0);
        Instantiate(smokePrefab, smokePosition, Quaternion.identity);

        smokeStarted = true;
        shrinkTimer = 0f;
        initialScale = metalObject.transform.localScale;

        Debug.Log("💨 Дым запущен, металл будет уменьшаться");
    }
}







