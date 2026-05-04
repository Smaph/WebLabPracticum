using UnityEngine;
using System.Collections;

public class TapClick : MonoBehaviour
{
    private Animation anim;
    private bool isOpen = false;

    [Header("Настройки Particle System")]
    [Tooltip("Перетащите сюда объект с Particle System (например, Fire)")]
    public GameObject particleObject;

    [Header("Настройки задержки")]
    [Tooltip("Задержка перед запуском Particle System (в секундах)")]
    public float particleDelay = 3f;

    private ParticleSystem particle;

    void Start()
    {
        // Получаем компонент Animation с этого же объекта
        anim = GetComponent<Animation>();

        if (anim == null)
        {
            Debug.LogError("Компонент Animation не найден на объекте " + gameObject.name);
        }

        // Получаем Particle System с указанного объекта
        if (particleObject != null)
        {
            particle = particleObject.GetComponent<ParticleSystem>();
            if (particle == null)
            {
                Debug.LogError("Particle System не найден на объекте " + particleObject.name);
            }
        }
    }

    void OnMouseDown()
    {
        if (!isOpen)
        {
            // Запускаем анимацию крана сразу
            if (anim != null)
            {
                anim.Play("SwitchOpening");
                Debug.Log("Кран открыт");
            }

            // Запускаем корутину для задержки Particle System
            StartCoroutine(PlayParticleWithDelay());

            isOpen = true;
        }
    }

    IEnumerator PlayParticleWithDelay()
    {
        Debug.Log("Ожидание " + particleDelay + " секунд перед запуском Particle System...");

        // Ждём указанное количество секунд
        yield return new WaitForSeconds(particleDelay);

        // Запускаем Particle System
        if (particle != null)
        {
            particle.Play();
            Debug.Log("Particle System запущен после задержки");
        }
    }
}