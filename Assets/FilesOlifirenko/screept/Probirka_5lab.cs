using UnityEngine;
using System.Collections;

public class TestTubeReactionV2 : MonoBehaviour
{
    public Material firstMaterial;         // этап 1
    public Material secondMaterial;        // этап 2
    public GameObject sedimentObject;      // осадок (готовый объект на сцене, отключённый)
    public GameObject smokePrefab;         // дым

    public Transform cylinderInside;       // цилиндр в пробирке
    public Transform smokeSpawnPoint;      // позиция для дыма

    private bool reactionDone = false;

    private void OnTriggerEnter(Collider other)
    {
        if (reactionDone) return;

        if (other.CompareTag("Pipette1") || other.CompareTag("Pipette2") || other.CompareTag("Pipette3"))
        {
            reactionDone = true;
            Debug.Log($"🧪 Реакция активирована от: {other.name}");

            StartCoroutine(HandleReactionSequence());

            // Попросим пипетку телепортироваться назад и отключиться
            PipetteController pipette = other.GetComponent<PipetteController>();
            if (pipette != null)
            {
                pipette.SendBackAndFreeze();
            }
        }
    }

    private IEnumerator HandleReactionSequence()
    {
        Renderer rend = null;

        if (cylinderInside != null && firstMaterial != null && secondMaterial != null)
        {
            rend = cylinderInside.GetComponent<Renderer>();
        }

        // Меняем цвет на первый материал
        if (rend != null)
        {
            rend.material = firstMaterial;
        }

        yield return new WaitForSeconds(1.0f);

        // Появляется дым
        if (smokePrefab != null && smokeSpawnPoint != null)
        {
            GameObject smoke = Instantiate(smokePrefab, smokeSpawnPoint.position, Quaternion.identity, transform);
            Debug.Log("💨 Дым создан");

            // Уничтожаем дым через 2 секунды
            Destroy(smoke, 2f);
        }

        yield return new WaitForSeconds(1.0f);

        // Меняем цвет на второй материал
        if (rend != null)
        {
            rend.material = secondMaterial;
        }

        yield return new WaitForSeconds(1.0f);

        // Активируем существующий объект осадка
        if (sedimentObject != null)
        {
            sedimentObject.SetActive(true);
            Debug.Log("🟫 Осадок активирован");
        }
        else
        {
            Debug.LogWarning("❌ sedimentObject не назначен!");
        }
    }
}



