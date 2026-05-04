using UnityEngine;

public class MetalFireController : MonoBehaviour
{
    public ParticleSystem fireParticlePrefab;
    private ParticleSystem fireParticleInstance;

    // Флаг, показывающий, подожжён ли металл
    public bool isBurned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BunsenBurner"))
        {
            FireToggle burner = other.GetComponent<FireToggle>();
            if (burner != null && burner.IsOn)
            {
                if (fireParticleInstance == null && fireParticlePrefab != null)
                {
                    fireParticleInstance = Instantiate(fireParticlePrefab, transform.position, Quaternion.identity, transform);
                    fireParticleInstance.Play();
                    isBurned = true; // Металл подожжён
                }
            }
        }
        else if (other.CompareTag("Stakan"))
        {
            RemoveFire();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Не убираем огонь при выходе из горелки — по условию
    }

    private void RemoveFire()
    {
        if (fireParticleInstance != null)
        {
            fireParticleInstance.Stop();
            Destroy(fireParticleInstance.gameObject, 2f);
            fireParticleInstance = null;
        }
        isBurned = false; // Огонь погас — сбрасываем флаг
    }
}




