using UnityEngine;

public class FireToggle : MonoBehaviour
{
    public ParticleSystem fireEffect;

    private bool isOn = false;

    public bool IsOn => isOn;  // Публичный геттер

    private void OnMouseDown()
    {
        if (fireEffect == null)
        {
            Debug.LogWarning("Не назначен ParticleSystem!");
            return;
        }

        if (isOn)
        {
            fireEffect.Stop();
            Debug.Log("Горелка выключена");
        }
        else
        {
            fireEffect.Play();
            Debug.Log("Горелка включена");
        }

        isOn = !isOn;
    }

}

