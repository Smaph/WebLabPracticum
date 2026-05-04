using UnityEngine;

public class PipetteDrag : MonoBehaviour
{
    private Vector3 startPosition;
    private bool isDragging = false;
    private Camera mainCamera;

    // Константа для фиксированной высоты Z
    private const float FIXED_Z = 1.54f;

    void Start()
    {
        startPosition = transform.position;
        mainCamera = Camera.main;
    }

    void OnMouseDown()
    {
        isDragging = true;
    }

    void OnMouseUp()
    {
        isDragging = false;
        transform.position = startPosition; // Вернуть пипетку на стартовую позицию
    }

    void Update()
    {
        // Отладка для проверки работы OnMouseDown
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Левая кнопка мыши нажата");
        }

        if (isDragging)
        {
            // Получаем позицию мыши в экранных координатах
            Vector3 mousePos = Input.mousePosition;

            // Создаём плоскость на высоте Z = 1.54, параллельную экрану
            Plane dragPlane = new Plane(Vector3.forward, new Vector3(0, 0, FIXED_Z));

            // Пускаем луч из камеры через позицию мыши
            Ray ray = mainCamera.ScreenPointToRay(mousePos);

            // Находим точку пересечения луча с плоскостью
            if (dragPlane.Raycast(ray, out float distance))
            {
                Vector3 worldPos = ray.GetPoint(distance);

                // Применяем позицию, сохраняя Z = 1.54
                transform.position = new Vector3(worldPos.x, worldPos.y, FIXED_Z);
            }
        }
    }
}