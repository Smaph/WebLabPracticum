using UnityEngine;

public class ValveController : MonoBehaviour
{
    public bool isOpen = false;

    [Header("Gas Effect")]
    public GameObject gasEffectPrefab;        // Префаб или объект с ParticleSystem
    public Transform spawnPoint;              // Где должен появляться газ
    private GameObject currentGasEffect;

    private void OnMouseDown()
    {
        isOpen = !isOpen;

        Debug.Log("Valve is now " + (isOpen ? "OPEN" : "CLOSED"));

        if (isOpen)
        {
            // Создаём или включаем газ
            if (gasEffectPrefab != null && spawnPoint != null)
            {
                if (currentGasEffect == null)
                {
                    currentGasEffect = Instantiate(gasEffectPrefab, spawnPoint.position, Quaternion.identity, spawnPoint);
                }

                var ps = currentGasEffect.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play();
                else currentGasEffect.SetActive(true);
            }
        }
        else
        {
            // Останавливаем газ
            if (currentGasEffect != null)
            {
                var ps = currentGasEffect.GetComponent<ParticleSystem>();
                if (ps != null) ps.Stop();
                else currentGasEffect.SetActive(false);
            }
        }
    }
}

