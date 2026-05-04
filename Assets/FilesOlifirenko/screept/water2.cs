using UnityEngine;

public class PetriWater2 : MonoBehaviour
{
    [Header("Материал после реакции")]
    public Material newMaterial;

    private Renderer waterRenderer;

    void Start()
    {
        waterRenderer = GetComponent<Renderer>();

        if (waterRenderer == null)
        {
            Debug.LogWarning("Renderer компонента воды не найден!");
        }
    }

    public void ChangeWaterMaterial()
    {
        if (waterRenderer == null || newMaterial == null)
        {
            Debug.LogWarning("Невозможно изменить материал воды: отсутствует Renderer или материал не назначен.");
            return;
        }

        waterRenderer.material = newMaterial;
        Debug.Log("Материал воды успешно изменён.");
    }
}
