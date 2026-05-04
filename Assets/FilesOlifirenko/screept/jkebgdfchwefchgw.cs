using UnityEngine;

public class CircleMoveOnWater : MonoBehaviour
{
    public float radius = 2f;       // Радиус круга
    public float speed = 1f;        // Скорость движения по кругу

    private bool moveInCircle = false;
    private float angle = 0f;
    private Vector3 centerPosition;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            moveInCircle = true;
            centerPosition = transform.position; // центр круга — точка пересечения
            angle = 0f;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            moveInCircle = false;
        }
    }

    void Update()
    {
        if (moveInCircle)
        {
            angle += speed * Time.deltaTime;  // изменяем угол
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            transform.position = centerPosition + new Vector3(x, 0, z);
        }
    }
}
