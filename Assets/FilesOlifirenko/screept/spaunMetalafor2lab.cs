using UnityEngine;

public class FlaskSpawner2 : MonoBehaviour
{
    public GameObject metalPrefab;
    public Transform spawnPoint;
    public Vector3 spawnScale = Vector3.one;

    void OnMouseDown()
    {
        // Создаем объект и сохраняем ссылку в metalInstance
        GameObject metalInstance = Instantiate(metalPrefab, spawnPoint.position, Quaternion.identity);

        // Меняем размер только что созданного объекта
        metalInstance.transform.localScale = spawnScale;
    }
}
