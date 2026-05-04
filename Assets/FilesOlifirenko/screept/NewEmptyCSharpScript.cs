using UnityEngine;

public class TweezerMetalTeleporter : MonoBehaviour
{
    public GameObject grabbedObject;  // Ссылка на захваченный металл, устанавливайте из основного скрипта пинцета

    private void OnTriggerEnter(Collider other)
    {
        if (grabbedObject != null && other.CompareTag("Stakan"))
        {
            TeleportMetalToBottomOfStakan(other.transform);
        }
    }

    private void TeleportMetalToBottomOfStakan(Transform stakanTransform)
    {
        Collider stakanCollider = stakanTransform.GetComponent<Collider>();
        if (stakanCollider != null)
        {
            Vector3 bottomPosition = stakanTransform.position;
            // смещаем вниз на половину высоты коллайдера (размер по Y)
            bottomPosition.y -= stakanCollider.bounds.size.y / 2;
            // можно добавить небольшое смещение вверх, чтобы металл не был "под землей"
            bottomPosition.y += 1.9f;

            grabbedObject.transform.SetParent(null);
            grabbedObject.transform.position = bottomPosition;

            Rigidbody metalRb = grabbedObject.GetComponent<Rigidbody>();
            if (metalRb != null)
            {
                metalRb.isKinematic = false;
                metalRb.useGravity = true;
            }

            grabbedObject = null;
        }
        else
        {
            Debug.LogWarning("У стакана нет коллайдера!");
        }
    }

}
