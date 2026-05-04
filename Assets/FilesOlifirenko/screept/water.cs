using UnityEngine;

public class PetriWater : MonoBehaviour
{
    private Renderer waterRenderer;
    public Material newMaterial;

    void Start()
    {
        waterRenderer = GetComponent<Renderer>();
        if (waterRenderer == null)
            Debug.LogWarning("Не найден Renderer для воды.");
    }

    public void ChangeWaterMaterial()
    {
        if (waterRenderer != null && newMaterial != null)
        {
            waterRenderer.material = newMaterial;
            Debug.Log("Материал воды изменен!");
        }
        else
        {
            Debug.LogWarning("Материал или Renderer не установлен!");
        }
    }
}





