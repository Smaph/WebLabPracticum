using UnityEngine;
using System.Collections;

public class FlaskSpawner : MonoBehaviour
{
    public GameObject metalPrefab;
    public Transform spawnPoint;

    public float radius = 0.2f;     // Радиус круга для движения
    public float speed = 2f;        // Скорость движения по кругу

    public GameObject fireParticlesPrefab;  // префаб огня
    public GameObject smokeParticlesPrefab; // префаб дыма

    void OnMouseDown()
    {
        GameObject spawned = Instantiate(metalPrefab, spawnPoint.position, Quaternion.identity);
        StartCoroutine(MoveInCircleAfterDelay(spawned, 1f));
    }

    IEnumerator MoveInCircleAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Добавляем движение по кругу
        CircleMover mover = obj.AddComponent<CircleMover>();
        mover.Initialize(radius, speed);

        // Создаем и привязываем частицы к объекту
        if (fireParticlesPrefab != null)
        {
            Vector3 offset = obj.transform.forward * 0.3f;
            GameObject fire = Instantiate(fireParticlesPrefab, obj.transform.position + offset + Vector3.up * 0.3f, Quaternion.identity);
            fire.transform.parent = obj.transform; // частицы двигаются вместе с металлом
        }
        if (smokeParticlesPrefab != null)
        {
            Vector3 offset2 = obj.transform.forward * 0.1f;
            GameObject smoke = Instantiate(smokeParticlesPrefab, obj.transform.position + offset2 + Vector3.up * 0.1f, Quaternion.identity);
            smoke.transform.parent = obj.transform;
        }
    }
}

public class CircleMover : MonoBehaviour
{
    private float radius;
    private float speed;
    private float angle = 0f;
    private Vector3 centerPosition;

    public void Initialize(float radius, float speed)
    {
        this.radius = radius;
        this.speed = speed;
        centerPosition = transform.position;
    }

    void Update()
    {
        angle += speed * Time.deltaTime;
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;
        transform.position = centerPosition + new Vector3(x, 0, z);
    }
}

