using UnityEngine;

public class PipetteCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            PetriWater petri = other.GetComponent<PetriWater>();
            if (petri != null)
            {
                petri.ChangeWaterMaterial();
            }
        }
    }
}