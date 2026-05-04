using UnityEngine;
using System.Collections;

public class TestTubeReaction : MonoBehaviour
{
    [Header("Объекты")]
    public GameObject metalObject;
    public GameObject pipetteObject;
    public Renderer cylinderRenderer;

    [Header("Материалы")]
    public Material intermediateMaterial;
    public Material finalMaterial;

    [Header("Настройки")]
    public float delayBetweenSteps = 2f;      // Задержка между этапами
    public float metalShrinkSpeed = 0.2f;     // Скорость уменьшения металла

    private bool hasMetal = false;
    private bool reactionStarted = false;

    void Start()
    {
        if (metalObject != null)
            hasMetal = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!reactionStarted && hasMetal && other.gameObject == pipetteObject)
        {
            Debug.Log("🧪 Пипетка пересекла пробирку, начинается реакция!");
            StartCoroutine(ReactionSequence());
        }
    }

    IEnumerator ReactionSequence()
    {
        reactionStarted = true;

        // Смена на промежуточный материал
        if (intermediateMaterial != null && cylinderRenderer != null)
        {
            cylinderRenderer.material = intermediateMaterial;
            Debug.Log("🔄 Материал цилиндра стал промежуточным");
        }

        yield return new WaitForSeconds(delayBetweenSteps);

        // Смена на финальный материал
        if (finalMaterial != null && cylinderRenderer != null)
        {
            cylinderRenderer.material = finalMaterial;
            Debug.Log("✅ Материал цилиндра стал финальным");
        }

        yield return new WaitForSeconds(0.5f);

        // Уменьшение и удаление металла
        if (metalObject != null)
        {
            Debug.Log("🧼 Металл начал уменьшаться");
            Vector3 originalScale = metalObject.transform.localScale;

            while (metalObject.transform.localScale.magnitude > 0.01f)
            {
                metalObject.transform.localScale = Vector3.Lerp(
                    metalObject.transform.localScale,
                    Vector3.zero,
                    Time.deltaTime * metalShrinkSpeed * 10f
                );
                yield return null;
            }

            Destroy(metalObject);
            Debug.Log("🫧 Металл полностью исчез");
        }
    }
}
