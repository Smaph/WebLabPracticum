using UnityEngine;
using System.Collections;

public class StakanController2 : MonoBehaviour
{
    public GameObject greenFirePrefab;       // Префаб зеленого огня (частицы)
    public Transform fireSpawnPoint;         // Точка для появления огня
    public GameObject sedimentObject;        // Объект осадка, который нужно уменьшать

    public GameObject pipette1;              // Первая пипетка
    public GameObject pipette2;              // Вторая пипетка

    private bool pipette1Visited = false;
    private bool pipette2Visited = false;

    private bool timerStarted = false;
    private float timeSinceBothPipettes = 0f;

    private bool reactionStarted = false;

    private void Update()
    {
        if (pipette1Visited && pipette2Visited && !timerStarted)
        {
            timerStarted = true;
            timeSinceBothPipettes = 0f;
            Debug.Log("⏱ Обе пипетки в стакане, стартуем таймер 10 секунд");
        }

        if (timerStarted && !reactionStarted)
        {
            timeSinceBothPipettes += Time.deltaTime;
            if (timeSinceBothPipettes >= 10f)
            {
                Debug.Log("✅ Прошло 10 секунд, реакция может быть запущена горящей лучинкой");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == pipette1)
        {
            pipette1Visited = true;
            Debug.Log("✅ Пипетка 1 вошла в стакан");
            return;
        }
        if (other.gameObject == pipette2)
        {
            pipette2Visited = true;
            Debug.Log("✅ Пипетка 2 вошла в стакан");
            return;
        }

        TorchController2 torch = other.GetComponent<TorchController2>();
        if (torch != null)
        {
            if (!pipette1Visited || !pipette2Visited)
            {
                Debug.Log("⚠️ Реакция невозможна — не все пипетки добавлены");
                return;
            }

            if (timeSinceBothPipettes < 10f)
            {
                Debug.Log("⚠️ Горящая лучинка вошла слишком рано — нужно подождать 10 секунд");
                return;
            }

            if (torch.IsBurning && !reactionStarted)
            {
                reactionStarted = true;
                Debug.Log("🔥 Горящая лучинка вошла, запускаем реакцию!");
                StartCoroutine(StartReaction());
            }
            else if (!torch.IsBurning)
            {
                Debug.Log("⚠️ Лучинка вошла, но не горит");
            }
        }
    }

    private IEnumerator StartReaction()
    {
        // Создаем зеленый огонь
        GameObject fire = Instantiate(greenFirePrefab, fireSpawnPoint.position, Quaternion.identity, fireSpawnPoint);
        Debug.Log("🌿 Зелёный огонь появился");

        // Уменьшаем осадок через 2 секунды
        yield return new WaitForSeconds(2f);
        if (sedimentObject != null)
        {
            sedimentObject.transform.localScale *= 0.5f;
            Debug.Log("⬇️ Осадок уменьшен в 2 раза");
        }

        // Держим огонь еще 3 секунды
        yield return new WaitForSeconds(3f);
        Destroy(fire);
        Debug.Log("🧯 Зелёный огонь исчез");
    }
}
