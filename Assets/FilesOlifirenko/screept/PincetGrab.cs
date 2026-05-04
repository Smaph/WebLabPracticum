using UnityEngine;

public class PincetGrab : MonoBehaviour
{
    public Transform grabPoint; // назначь точку между лапками

    private GameObject grabbedObject;

    void OnTriggerStay(Collider other)
    {
        if (Input.GetMouseButtonDown(1) && grabbedObject == null)
        {
            if (other.CompareTag("Metal"))
            {
                grabbedObject = other.gameObject;
                grabbedObject.transform.SetParent(grabPoint);
                grabbedObject.transform.localPosition = Vector3.zero;
                grabbedObject.transform.localRotation = Quaternion.identity;

                Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
        }

        if (Input.GetMouseButtonDown(0) && grabbedObject != null)
        {
            grabbedObject.transform.SetParent(null);

            Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;

            grabbedObject = null;
        }
    }
}

