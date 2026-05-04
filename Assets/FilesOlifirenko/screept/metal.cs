using UnityEngine;

public class Metal : MonoBehaviour
{
    public enum MetalType { Type1, Type2, Type3 }
    public MetalType metalType;

    [Header("Точки в чашках")]
    public Transform[] petriPoints;

    [Header("Эффекты")]
    public GameObject firePrefab;
    public GameObject smokePrefab;

    private bool isReacting = false;
    private Vector3 rotationCenter;
    private float angle = 0f;
    private float rotationSpeed;
    private float rotationRadius = 2f; // увеличил радиус для видимости

    void Start()
    {
        rotationSpeed = metalType switch
        {
            MetalType.Type1 => 3f,
            MetalType.Type2 => 1.5f,
            MetalType.Type3 => 0.5f,
            _ => 1f
        };

        Debug.Log($"Metal {gameObject.name} started with type {metalType} and rotation speed {rotationSpeed}");
    }
    void Update()
    {
        if (isReacting)
        {
            angle += rotationSpeed * Time.deltaTime;
            float x = Mathf.Cos(angle) * rotationRadius;
            float z = Mathf.Sin(angle) * rotationRadius;

            Vector3 newPos = new Vector3(rotationCenter.x + x, transform.position.y, rotationCenter.z + z);
            Debug.Log($"Moving metal to {newPos}");
            transform.position = newPos;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Metal {gameObject.name} touched {other.gameObject.name} with tag {other.tag}");

        if (isReacting)
        {
            Debug.Log("Reaction already started, ignoring further triggers.");
            return;
        }

        if (other.CompareTag("Petri"))
        {
            Debug.Log($"Metal {gameObject.name} collided with Petri cup {other.gameObject.name}");
            rotationCenter = transform.position;
            StartReaction();
        }
    }

    private void StartReaction()
    {
        isReacting = true;
        Debug.Log($"Metal {gameObject.name} reaction started. Rotation center set at {rotationCenter}");

        if ((metalType == MetalType.Type1 || metalType == MetalType.Type2) && firePrefab != null)
        {
            GameObject fire = Instantiate(firePrefab, transform.position, Quaternion.identity);
            fire.transform.SetParent(transform);
            Debug.Log("Fire effect instantiated.");
        }

        if (smokePrefab != null)
        {
            GameObject smoke = Instantiate(smokePrefab, transform.position, Quaternion.identity);
            smoke.transform.SetParent(transform);
            Debug.Log("Smoke effect instantiated.");
        }
    }
}


















